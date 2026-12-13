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
    /// StockEdit.xaml 的交互逻辑
    /// </summary>
    public partial class StockEdit : MetroWindow
    {
        public StockEdit()
        {
            InitializeComponent();
        }

        public StockEdit(ViewModel.StockDisplay item)
        {
            InitializeComponent();
        }
    }
}
