using MahApps.Metro.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WMS.View
{
    /// <summary>
    /// StockRemove.xaml 的交互逻辑
    /// </summary>
    public partial class StockRemove : MetroWindow
    {
        public StockRemove()
        {
            InitializeComponent();
        }
        public StockRemove(ViewModel.StockDisplay item)
        {
            InitializeComponent();
        }
    }
}
