using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WMS.Model;
using WMS.View;

namespace WMS.ViewModel
{
    //出库操作记录接收类
    public class StockOutDisplay
    {
        public string OutNo { get; set; }        // 出库单号
        public string ProductName { get; set; }  // 商品名称
        public decimal OutQuantity { get; set; } // 出库数量
        public string HandlerName { get; set; }  // 经办人
        public string WitnessName { get; set; }  // 确认人 (对应表里的 witness)
        public string Purpose { get; set; }      // 用途
        public string Remark { get; set; }       // 备注
        public DateTime? OutTime { get; set; }   // 出库时间
    }
    public class StockOutViewModel : ViewModelBase
    {
        //出库操作数据集
        public ObservableCollection<StockOutDisplay> OutRecordList { get; set; }
            = new ObservableCollection<StockOutDisplay>();

        //出库单据属性
        public string _outNo;
        public string OutNo
        {
            get => _outNo;
            set => Set(ref _outNo, value);
        }

        public string _productName;
        public string ProductName
        {
            get => _productName;
            set => Set(ref _productName, value);
        }

        public string _outQuanity;
        public string OutQuanity
        {
            get => _outQuanity;
            set => Set(ref _outQuanity, value);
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

        public string _purpose;
        public string Purpose
        {
            get => _purpose;
            set => Set(ref _purpose, value);
        }

        public string _remark;
        public string Remark
        {
            get => _remark;
            set => Set(ref _remark, value);
        }

        //出库单据命令
        //出库提交命令
        public ICommand StockOut { get; }
        //入库清空提交命令
        public ICommand StockOutClear { get; }




        public StockOutViewModel()
        {
            LoadData();
            StockOut = new RelayCommand(ExecuteStockOut);
            StockOutClear = new RelayCommand(ExecuteStockOutCancel);
        }

        

    //入库取消提交任务函数
    private void ExecuteStockOutCancel()
    {
        OutNo = string.Empty;
        ProductName = string.Empty;
        OutQuanity = string.Empty;
        Handler = string.Empty;
        Witness = string.Empty;
        Purpose = string.Empty;
        Remark = string.Empty;
    }

        private void ExecuteStockOut()
        {

            if (string.IsNullOrWhiteSpace(OutNo) || string.IsNullOrWhiteSpace(ProductName) ||
                string.IsNullOrWhiteSpace(OutQuanity) || string.IsNullOrWhiteSpace(Handler) ||
                string.IsNullOrWhiteSpace(Witness))
            {
                MessageBox.Show("请填写出库单据信息完整！(单号、商品、数量、经办人、确认人不能为空)");
                return;
            }


            if (!decimal.TryParse(OutQuanity, out decimal qty) || qty <= 0)
            {
                MessageBox.Show("出库数量必须是大于 0 的有效数字！");
                return;
            }

            try
            {
                using (var uow = new UnitOfWork())
                {
                    var outRecordRepo = uow.Repository<OutRecord>();
                    var outItemRepo = uow.Repository<OutRecordItem>();
                    var productRepo = uow.Repository<Product>();
                    var userRepo = uow.Repository<UserInfo>();

                    var product = productRepo.Query().FirstOrDefault(p => p.product_name == ProductName);
                    if (product == null)
                    {
                        MessageBox.Show($"找不到商品：【{ProductName}】！");
                        return;
                    }

                    if (product.quantity < qty)
                    {
                        MessageBox.Show($"出库失败！商品【{ProductName}】库存不足。\n当前库存：{product.quantity}，您尝试出库：{qty}");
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


                    var newOutRecord = new OutRecord
                    {
                        out_no = OutNo,
                        handler = handlerUser.id,
                        witness = witnessUser.id,
                        purpose = Purpose,
                        remark = Remark,
                        out_time = DateTime.Now
                    };
                    outRecordRepo.Add(newOutRecord);
                    uow.Complete();


                    var newOutItem = new OutRecordItem
                    {
                        out_id = newOutRecord.id,
                        product_id = product.id,
                        out_quantity = qty
                    };
                    outItemRepo.Add(newOutItem);


                    product.quantity -= qty;

                    uow.Complete();

                    MessageBox.Show("出库成功！");

                    LoadData();
                    ExecuteStockOutCancel();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"出库失败：{ex.Message}");
            }
        }

        private void LoadData()
        {
            using (var uow = new UnitOfWork())
            {

                var outRecordQuery = uow.Repository<OutRecord>().Query();
                var outItemQuery = uow.Repository<OutRecordItem>().Query();
                var productQuery = uow.Repository<Product>().Query();
                var userQuery = uow.Repository<UserInfo>().Query();

                var query = from outR in outRecordQuery
                            join ori in outItemQuery on outR.id equals ori.out_id
                            join p in productQuery on ori.product_id equals p.id
                            join h in userQuery on outR.handler equals h.id into handlerJoin
                            from handler in handlerJoin.DefaultIfEmpty()
                            join w in userQuery on outR.witness equals w.id into witnessJoin
                            from witness in witnessJoin.DefaultIfEmpty()
                            orderby outR.out_time descending // 按时间倒序                          
                            select new StockOutDisplay
                            {
                                OutNo = outR.out_no,
                                ProductName = p.product_name,
                                OutQuantity = ori.out_quantity,
                                HandlerName = handler != null ? (handler.real_name ?? handler.username) : "未知",
                                WitnessName = witness != null ? (witness.real_name ?? witness.username) : "无",
                                Purpose = outR.purpose,
                                Remark = outR.remark,
                                OutTime = outR.out_time
                            };

                var result = query.ToList();
                OutRecordList.Clear();
                foreach (var item in result)
                {
                    OutRecordList.Add(item);
                }
            }
        }
    }


}

