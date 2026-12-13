using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WMS.Model;

namespace WMS.ViewModel
{
    public class StockEditViewModel : ViewModelBase
    {
        private readonly int _productId;

        private string _productNo;
        public string ProductNo
        {
            get => _productNo;
            set => Set(ref _productNo, value);
        }

        private string _productName;
        public string ProductName
        {
            get => _productName;
            set => Set(ref _productName, value);
        }

        private string _category;
        public string Category
        {
            get => _category;
            set => Set(ref _category, value);
        }

        private string _place;
        public string Place
        {
            get => _place;
            set => Set(ref _place, value);
        }

        private string _price;
        public string Price
        {
            get => _price;
            set => Set(ref _price, value);
        }

        private string _quantity;
        public string Quantity
        {
            get => _quantity;
            set => Set(ref _quantity, value);
        }


        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public StockEditViewModel(StockDisplay item) {
            _productId = item.ProductID;
            ProductNo = item.ProductNo;
            ProductName = item.ProductName;
            Category = item.Category;
            Place = item.Plcae; // 注意 StockDisplay 里的拼写是 Plcae
            Price = item.Price.ToString("0.##");
            Quantity = item.Quantity.ToString("0.##");

            SaveCommand = new RelayCommand<Window>(ExecuteSaveCommand);
            CancelCommand = new RelayCommand<Window>(ExecuteCancelCommand);
        }

        private void ExecuteSaveCommand(Window w)
        {
            
            if (string.IsNullOrWhiteSpace(ProductNo) || string.IsNullOrWhiteSpace(ProductName))
            {
                MessageBox.Show("商品编号和名称不能为空", "提示");
                return;
            }
            if (!decimal.TryParse(Price, out var parsedPrice) || parsedPrice < 0)
            {
                MessageBox.Show("单价必须是大于等于 0 的数字", "提示");
                return;
            }
            if (!decimal.TryParse(Quantity, out var parsedQuantity) || parsedQuantity < 0)
            {
                MessageBox.Show("库存必须是大于等于 0 的数字", "提示");
                return;
            }

            
            try
            {
                using (var uow = new UnitOfWork())
                {
                    var repo = uow.Repository<Product>();

                    
                    var entity = repo.Query().FirstOrDefault(p => p.id == _productId);
                    if (entity == null)
                    {
                        MessageBox.Show("商品不存在，可能已被删除", "提示");
                        w.DialogResult = false;
                        return;
                    }

                    
                    if (repo.Query().Any(p => p.product_no == ProductNo.Trim() && p.id != _productId))
                    {
                        MessageBox.Show("该商品编号已被其他商品使用", "提示");
                        return;
                    }

                    
                    entity.product_no = ProductNo.Trim();
                    entity.product_name = ProductName.Trim();
                    entity.category = Category?.Trim();
                    entity.place = Place?.Trim();
                    entity.price = parsedPrice;
                    entity.quantity = parsedQuantity;
                    entity.update_time = DateTime.Now; 

                    
                    var affected = uow.Complete();
                    if (affected <= 0)
                    {
                        MessageBox.Show("修改失败：数据库未发生改变", "提示");
                        return;
                    }
                }

                MessageBox.Show("修改成功", "提示");
                if (w != null)
                {
                    w.DialogResult = true; // 自动关窗
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("保存失败：" + ex.Message, "错误");
            }
        }

        private void ExecuteCancelCommand(Window w) 
        {
            if (w != null)
            {
                w.DialogResult = false;
            }
        }
       
    }
}
