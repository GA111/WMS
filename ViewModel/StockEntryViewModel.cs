using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using GalaSoft.MvvmLight.Helpers;
using GalaSoft.MvvmLight.Messaging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WMS.Model;

namespace WMS.ViewModel
{
    //入库操作记录数据的接收类
    public class StockEntryDisplay
    {
        public string PutNo { get; set; }        // 入库单号
        public string ProductName { get; set; }  // 商品名称
        public decimal PutQuantity { get; set; } // 入库数量
        public string Supplier { get; set; }     // 供应商
        public string HandlerName { get; set; }  // 经办人
        public string WitnessName { get; set; }  // 对接人 (witness)
        public string Remark { get; set; }       // 备注
        public DateTime? PutTime { get; set; }   // 入库时间
    }


    public class StockEntryViewModel : ViewModelBase
    {
        //入库操作记录数据集
        public ObservableCollection<StockEntryDisplay> EntryRecordList { get; set; }
           = new ObservableCollection<StockEntryDisplay>();

        //入库单据属性
        public string _entryNo;
        public string EntryNo
        {
            get => _entryNo;
            set => Set(ref _entryNo, value);
        }

        public string _productName;
        public string ProductName
        {
            get => _productName;
            set => Set(ref _productName, value);
        }

        public string _entryQuanity;
        public string EntryQuanity
        {
            get => _entryQuanity;
            set => Set(ref _entryQuanity, value);
        }

        public string _supplier;
        public string Supplier
        {
            get => _supplier;
            set => Set(ref _supplier, value);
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

        //入库单据命令
        public ICommand StockEntry { get; }
       
        public ICommand StockEntryClear { get; }


        public StockEntryViewModel()
        {
            LoadData();
            StockEntry = new RelayCommand(ExecuteStockEntry);
            StockEntryClear = new RelayCommand(ExecuteStockEntryCancel);
        }

        //入库提交任务函数
        private void ExecuteStockEntry()
        {
            if (string.IsNullOrWhiteSpace(EntryNo) || string.IsNullOrWhiteSpace(ProductName) ||
               string.IsNullOrWhiteSpace(EntryQuanity) || string.IsNullOrWhiteSpace(Handler) ||
               string.IsNullOrWhiteSpace(Witness)
               )
            {
                MessageBox.Show("请填写入库单据信息完整！(单号、商品、数量、经办人、确认人不能为空)");
                return;
            }
            if (!decimal.TryParse(EntryQuanity, out decimal qty) || qty <= 0)
            {
                MessageBox.Show("入库数量必须是大于 0 的有效数字！");
                return;
            }

            try
            {
                using (var uow = new UnitOfWork())
                {
                    var putRecordRepo = uow.Repository<PutRecord>();
                    var putItemRepo = uow.Repository<PutRecordItem>();
                    var productRepo = uow.Repository<Product>();
                    var userRepo = uow.Repository<UserInfo>();

                    //================入库主表数据更新==========
                    var product = productRepo.Query().FirstOrDefault(p => p.product_name == ProductName);
                    if (product == null)
                    {
                        MessageBox.Show($"找不到商品：【{ProductName}】！");
                        return;
                    }

                    var handlerUser = userRepo.Query().FirstOrDefault(u => u.real_name == Handler || u.username == Handler);
                    if (handlerUser == null)
                    {
                        MessageBox.Show($"找不到经办人：【{Handler}】！");
                        return;
                    }

                    var witnessUser = userRepo.Query().FirstOrDefault(u => u.real_name == Witness || u.username == Witness);
                    if (witnessUser == null)
                    {
                        MessageBox.Show($"找不到确认人：【{Witness}】！");
                        return;
                    }

                    var newPutRecord = new PutRecord
                    {
                        put_no = EntryNo,
                        supplier = Supplier,
                        handler = handlerUser.id,      // 存用户ID
                        witness = witnessUser.id,      // 存用户ID
                        remark = Remark,
                        put_time = DateTime.Now
                    };

                    putRecordRepo.Add(newPutRecord);
                    uow.Complete();

                    //================入库明细表数据更新==========
                    var newPutItem = new PutRecordItem
                    {
                        put_id = newPutRecord.id,  // 拿到刚才生成的主表ID
                        product_id = product.id,   // 商品ID
                        put_quantity = qty         // 入库数量
                    };
                    putItemRepo.Add(newPutItem);

                    product.quantity += qty;


                    uow.Complete();

                    MessageBox.Show("入库成功！");

                    LoadData();
                    ExecuteStockEntryCancel();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"入库失败：{ex.Message}");
            }

                           
            
        }




        //入库取消提交任务函数
        private void ExecuteStockEntryCancel()
        {
            EntryNo = string.Empty;
            ProductName = string.Empty;
            EntryQuanity = string.Empty;
            Supplier = string.Empty;
            Handler = string.Empty;
            Witness = string.Empty;
            Remark = string.Empty;
        }
        private void LoadData()
        {

            using (var uow = new UnitOfWork())
            {
                var putRecordQuery = uow.Repository<PutRecord>().Query();
                var putItemQuery = uow.Repository<PutRecordItem>().Query();
                var productQuery = uow.Repository<Product>().Query();
                var userQuery = uow.Repository<UserInfo>().Query();

                var query = from pr in putRecordQuery
                            join pri in putItemQuery on pr.id equals pri.put_id
                            join p in productQuery on pri.product_id equals p.id                          
                            join h in userQuery on pr.handler equals h.id into handlerJoin
                            from handler in handlerJoin.DefaultIfEmpty()
                            join w in userQuery on pr.witness equals w.id into witnessJoin
                            from witness in witnessJoin.DefaultIfEmpty()
                            orderby pr.put_time descending
                            select new StockEntryDisplay
                            {
                                PutNo = pr.put_no,
                                ProductName = p.product_name,
                                PutQuantity = pri.put_quantity,
                                Supplier = pr.supplier,
                                // 经办人为空时的容错处理
                                HandlerName = handler != null ? (handler.real_name ?? handler.username) : "未知",
                                // 对接人为空时的容错处理（可能入库时没填对接人）
                                WitnessName = witness != null ? (witness.real_name ?? witness.username) : "无",
                                Remark = pr.remark,
                                PutTime = pr.put_time
                            };

                var result = query.ToList();
                EntryRecordList.Clear();
                foreach (var item in result)
                {
                    EntryRecordList.Add(item);
                }


            }
        }
    }
}
