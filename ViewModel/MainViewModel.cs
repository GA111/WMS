using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WMS.Model;
using WMS.View;

namespace WMS.ViewModel
{
    public class MainViewModel : ViewModelBase
    {
        //================属性集==============
        //contentcontrol切换页面，保存xaml对象
        private object _currentContent;
        public object CurrentContent
        {
            get { return _currentContent; }
            set { Set(ref _currentContent, value); } 
        }

        

        //====================命令集====================
        public ICommand NavCommand { get; }

        public MainViewModel()
        {
            NavCommand = new RelayCommand<String>(ExecuteNav);
        }

        //导航任务函数
        private void ExecuteNav(string arg)
        {
            if (string.IsNullOrEmpty(arg)) return;

            switch (arg)
            {
                case "页面1": CurrentContent = new Index(); break;
                case "页面2": CurrentContent = new StockManagement(); break;
                case "页面3": CurrentContent = new StockEntry(); break;
                case "页面4": CurrentContent = new StockOut(); break;
                case "页面5": CurrentContent = new CountProduct(); break;
                case "页面6": CurrentContent = new Person(); break;
                default: MessageBox.Show("位置错误"); break;
            }
        }
       
    }
}


