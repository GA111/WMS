using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WMS.Model;

namespace WMS.ViewModel
{
    //盘点表数据接收
    public class CountProductDisplay
    {
        public string CountNo { get; set; }       // 盘点单号
        public string ProductName { get; set; }  // 商品名称
        public decimal BookQuantity { get; set; } // 账面数量       
        public decimal RealQuantity { get; set; }   // 实际数量
        public decimal DiffQuantity { get; set; }   // 差异
        public string HandlerName { get; set; }  // 经办人
        public string WitnessName { get; set; }  // 见证人 (witness)
        public string Remark { get; set; }       // 备注
        public DateTime? CountTime { get; set; }   // 盘点时间
    }
    public class CountProductViewModel : ViewModelBase
    {
        //盘点记录数据集
        public ObservableCollection<CountProductDisplay> CountRecordList { get; set; } = new ObservableCollection<CountProductDisplay>();


        //盘点单据属性
        public string _countNo;
        public string CountNo
        {
            get => _countNo;
            set => Set(ref _countNo, value);
        }

        public string _productName;
        public string ProductName
        {
            get => _productName;
            set
            {
                if (Set(ref _productName, value))
                {
                    FetchBookQty();
                }
            }

        }

        public string _bookQty;
        public string BookQty
        {
            get => _bookQty;
            set => Set(ref _bookQty, value);
        }


        public string _countQty;
        public string CountQty
        {
            get => _countQty;
            set => Set(ref _countQty, value);
        }

        public string _handler;
        public string Handler
        {
            get => _handler;
            set => Set(ref _handler, value);
        }

        public string _witness;
        public string Witness
        {
            get => _witness;
            set => Set(ref _witness, value);
        }

        public string _remark;
        public string Remark
        {
            get => _remark;
            set => Set(ref _remark, value);
        }

        //盘点单据命令
        public ICommand CountProductCommit { get; }
        public ICommand CountProductClear { get; }


        public CountProductViewModel()
        {
            LoadData();
            CountProductCommit = new RelayCommand(ExecuteCountCommit);
            CountProductClear = new RelayCommand(ExecuteCountClear);
        }


        //查询库存量
        private void FetchBookQty()
        {           
            if (string.IsNullOrWhiteSpace(ProductName))
            {
                BookQty = string.Empty;
                return;
            }

            try
            {
                using (var uow = new UnitOfWork())
                {                   
                    var product = uow.Repository<Product>().Query()
                        .AsNoTracking() 
                        .FirstOrDefault(p => p.product_name == ProductName);

                    if (product != null)
                    {                      
                        BookQty = (product.quantity ?? 0).ToString();
                    }
                    else
                    {
                        BookQty = "查无此商品";
                    }
                }
            }
            catch (Exception)
            {
                BookQty = "查询异常";
            }
        }


        //单盘单据-命令任务函数

        //盘点单据-提交盘点命令的任务函数
        private void ExecuteCountCommit()
        {

            if (string.IsNullOrWhiteSpace(CountNo) || string.IsNullOrWhiteSpace(ProductName) ||
                string.IsNullOrWhiteSpace(CountQty) || string.IsNullOrWhiteSpace(Handler) ||
                string.IsNullOrWhiteSpace(Witness)
                )
            {
                MessageBox.Show("请填写盘点单据信息完整！(单号、商品、实盘数量、清点人、见证人不能为空)");
                return;
            }

            if (!decimal.TryParse(CountQty, out decimal realQty) || realQty < 0)
            {
                MessageBox.Show("实际数量必须是大于等于 0 的有效数字！");
                return;
            }

            try
            {
                using (var uow = new UnitOfWork())
                {
                    var checkRecordRepo = uow.Repository<CheckRecord>();
                    var checkItemRepo = uow.Repository<CheckRecordItem>();
                    var productRepo = uow.Repository<Product>();
                    var userRepo = uow.Repository<UserInfo>();


                    var product = productRepo.Query().FirstOrDefault(p => p.product_name == ProductName);
                    if (product == null)
                    {
                        MessageBox.Show($"找不到商品：【{ProductName}】！");
                        return;
                    }


                    var handlerUser = userRepo.Query().FirstOrDefault(u => u.real_name == Handler || u.username == Handler);
                    if (handlerUser == null)
                    {
                        MessageBox.Show($"找不到清点人：【{Handler}】！");
                        return;
                    }

                    var witnessUser = userRepo.Query().FirstOrDefault(u => u.real_name == Witness || u.username == Witness);
                    if (witnessUser == null)
                    {
                        MessageBox.Show($"找不到见证人：【{Witness}】！");
                        return;
                    }


                    decimal bookQty = (decimal)product.quantity;
                    decimal diffQty = realQty - bookQty;


                    var newCheckRecord = new CheckRecord
                    {
                        check_no = CountNo,
                        handler = handlerUser.id,
                        witness = witnessUser.id,
                        remark = Remark,
                        handle_time = DateTime.Now
                    };
                    checkRecordRepo.Add(newCheckRecord);
                    uow.Complete();


                    var newCheckItem = new CheckRecordItem
                    {
                        check_id = newCheckRecord.id,
                        product_id = product.id,
                        book_qty = bookQty,
                        real_qty = realQty,
                        diff_qty = diffQty
                    };
                    checkItemRepo.Add(newCheckItem);


                    product.quantity = realQty;

                    uow.Complete();

                    MessageBox.Show($"盘点成功！\n账面: {bookQty}, 实盘: {realQty}, 差异: {diffQty}");

                    LoadData();
                    ExecuteCountClear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"盘点失败：{ex.Message}");
            }

        }
        //盘点单据-清空命令的任务函数
        private void ExecuteCountClear()
        {
            CountNo = string.Empty;
            ProductName = string.Empty;
            BookQty = string.Empty;
            CountQty = string.Empty;
            Handler = string.Empty;
            Witness = string.Empty;
            Remark = string.Empty;

        }
        private void LoadData()
        {
            using (var uow = new UnitOfWork())
            {
                var checkRecordQuery = uow.Repository<CheckRecord>().Query();
                var checkItemQuery = uow.Repository<CheckRecordItem>().Query();
                var productQuery = uow.Repository<Product>().Query();
                var userQuery = uow.Repository<UserInfo>().Query();

                var query = from cr in checkRecordQuery
                            join cri in checkItemQuery on cr.id equals cri.check_id
                            join p in productQuery on cri.product_id equals p.id
                            join h in userQuery on cr.handler equals h.id into handlerJoin
                            from handler in handlerJoin.DefaultIfEmpty()
                            join w in userQuery on cr.witness equals w.id into witnessJoin
                            from witness in witnessJoin.DefaultIfEmpty()
                            orderby cr.handle_time descending
                            select new CountProductDisplay
                            {
                                CountNo = cr.check_no,
                                ProductName = p.product_name,
                                BookQuantity = cri.book_qty,
                                RealQuantity = cri.real_qty,
                                DiffQuantity = cri.diff_qty,
                                HandlerName = handler != null ? (handler.real_name ?? handler.username) : "未知",
                                WitnessName = witness != null ? (witness.real_name ?? witness.username) : "无",
                                Remark = cr.remark,
                                CountTime = cr.handle_time
                            };

                var result = query.ToList();
                CountRecordList.Clear();
                foreach (var item in result)
                {
                    CountRecordList.Add(item);
                }


            }
        }
    }
}
