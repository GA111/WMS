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
    public class StockRemoveViewModel : ViewModelBase
    {
        private readonly int _productId;

        private string _message;
        public string Message
        {
            get => _message;
            set => Set(ref _message, value);
        }

        public ICommand ConfirmCommand { get; }
        public ICommand CancelCommand { get; }


        public StockRemoveViewModel(StockDisplay item)
        {
            _productId = item.ProductID;
            
            Message = $"确定要删除商品「{item.ProductName}」吗？\n删除后不可恢复。";

            ConfirmCommand = new RelayCommand<Window>(ExecuteConfirmCommand);
            CancelCommand = new RelayCommand<Window>(ExecuteCancelCommand);
        }

        private void ExecuteConfirmCommand(Window w)
        {
            try
            {
                using (var uow = new UnitOfWork())
                {
                    var repo = uow.Repository<Product>();

                    var entity = repo.Query().FirstOrDefault(p => p.id == _productId);
                    if (entity == null)
                    {
                        MessageBox.Show("该商品不存在，可能已被删除", "提示");
                        if (w != null) w.DialogResult = false;
                        return;
                    }

                    repo.Remove(entity);
                    var affected = uow.Complete();

                    if (affected <= 0)
                    {
                        MessageBox.Show("删除失败：数据库未发生改变", "提示");
                        return;
                    }
                }

                MessageBox.Show("删除成功", "提示");
               
                if (w != null)
                {
                    w.DialogResult = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("删除失败：" + ex.Message, "错误");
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

