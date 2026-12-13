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
    public class StockAddViewModel : ViewModelBase
    {
        public string _productNo;
        public string ProductNo
        {
            get => _productNo;
            set => Set(ref _productNo,value);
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


        public StockAddViewModel() {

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
            if (!decimal.TryParse(Price, out var price) || price < 0)
            {
                MessageBox.Show("单价必须是大于等于 0 的数字", "提示");
                return;
            }
            if (!decimal.TryParse(Quantity, out var quantity) || quantity < 0)
            {
                MessageBox.Show("库存必须是大于等于 0 的数字", "提示");
                return;
            }

            
            try
            {
                using (var uow = new UnitOfWork())
                {
                    var repo = uow.Repository<Product>();
                    
                    if (repo.Query().Any(p => p.product_no == ProductNo.Trim()))
                    {
                        MessageBox.Show("该商品编号已存在", "提示");
                        return;
                    }

                    var entity = new Product
                    {
                        product_no = ProductNo.Trim(),
                        product_name = ProductName.Trim(),
                        category = Category?.Trim(),
                        place = Place?.Trim(),
                        price = price,      
                        quantity = quantity,   
                        create_time = DateTime.Now,
                        update_time = DateTime.Now
                    };

                    repo.Add(entity);                    
                    var affected = uow.Complete();
                    if (affected <= 0)
                    {
                        MessageBox.Show("新增失败：数据库未写入任何记录", "提示");
                        return;
                    }
                }

                MessageBox.Show("新增成功", "提示");
                if (w != null)
                {
                    w.DialogResult = true;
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
