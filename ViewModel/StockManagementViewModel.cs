using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WMS.Model;
using WMS.View;

namespace WMS.ViewModel
{
    public class StockDisplay
    {
        public int ProductID { get; set; }               //商品序号
        public string ProductNo { get; set; }           // 商品编号
        public string ProductName { get; set; }         // 商品名称
        public string Category { get; set; }            // 商品名称
        public decimal Quantity { get; set; }           // 库存
        public decimal Price { get; set; }              // 单价                                               
        public string Plcae { get; set; }               // 存储位置
        public DateTime? CreateTime { get; set; }       // 创建时间
        public DateTime? UpdateTime { get; set; }       // 更新时间       
    }
    public class StockManagementViewModel : ViewModelBase
    {
        //商品名称/编号搜索
        public string _productSearch;
        public string ProductSearch
        {
            get => _productSearch;
            set=>Set(ref _productSearch, value);
        }

        //商品种类搜索
        public string _categorySearch;
        public string CategorySearch
        {
            get=> _categorySearch;
            set => Set(ref _categorySearch, value);
        }

        //存放位置查询
        public string _placeSearch;
        public string PlaceSearch
        {
            get => _placeSearch;
            set => Set(ref _placeSearch, value);
        }

        //商品表数据集
        public ObservableCollection<StockDisplay> ProductLists { get; set; } = new ObservableCollection<StockDisplay>();

        //combox全部分类数据集
        public ObservableCollection<string> CategoryLists { get; set; } = new ObservableCollection<string>();
        //combox全部位置数据集
        public ObservableCollection<string> PlaceLists { get; set; } = new ObservableCollection<string>();

        //查询按钮命令
        public ICommand SearchCommand { get; }

        //重置按钮命令
        public ICommand ResetCommand { get; }

        //新增商品按钮命令
        public ICommand AddProductCommand { get; }

        //Datagrid删除按钮命令
        public ICommand EditCommand {  get; }
        //DataGrid编辑按钮命令
        public ICommand DeleteCommand { get; }

        public StockManagementViewModel() {
            LoadData();
            SearchCommand = new RelayCommand(ExecuteSearchCommand);
            ResetCommand = new RelayCommand(ExecuteResetCommand);
            AddProductCommand = new RelayCommand(ExecuteAddProductCommand);
            EditCommand = new RelayCommand<StockDisplay>(ExecuteEditCommand);
            DeleteCommand = new RelayCommand<StockDisplay>(ExecuteDeleteCommand);
        }

        //页面数据初始化
        private void LoadData()
        {
            LoadFilterOptions();          // 初始化下拉框选项
            ProductSearch = string.Empty;
            CategorySearch = "全部分类";
            PlaceSearch = "全部位置";
            QueryData();                 //按条件查询数据
        }

        //页面下拉框初始化
        private void LoadFilterOptions()
        {
            using (var uow = new UnitOfWork())
            {
                var q = uow.Repository<Product>().Query();

                var categories = q.Where(p => p.category != null)
                                  .Select(p => p.category)
                                  .Distinct()
                                  .ToList();

                var places = q.Where(p => p.place != null)
                              .Select(p => p.place)
                              .Distinct()
                              .ToList();

                CategoryLists.Clear();
                CategoryLists.Add("全部分类");
                foreach (var c in categories) CategoryLists.Add(c);

                PlaceLists.Clear();
                PlaceLists.Add("全部位置");
                foreach (var pl in places) PlaceLists.Add(pl);
            }
        }

        private void QueryData()
        {
            using (var uow = new UnitOfWork())
            {
                var q = uow.Repository<Product>().Query();

                /* 
                var q = Query();              
                if (A) q = q.Where(A);        
                if (B) q = q.Where(B);        
                if (C) q = q.Where(C);
                */
                // 1) 商品名称/编号模糊搜索
                if (!string.IsNullOrWhiteSpace(ProductSearch))
                {
                    var kw = ProductSearch.Trim();
                    q = q.Where(p => p.product_name.Contains(kw)
                                  || p.product_no.Contains(kw));
                }

                // 2) 分类（排除“全部分类”占位项）
                if (!string.IsNullOrWhiteSpace(CategorySearch) && CategorySearch != "全部分类")
                {
                    q = q.Where(p => p.category == CategorySearch);
                }

                // 3) 位置（排除“全部位置”占位项）
                if (!string.IsNullOrWhiteSpace(PlaceSearch) && PlaceSearch != "全部位置")
                {
                    q = q.Where(p => p.place == PlaceSearch);
                }

                var result = q.Select(p => new StockDisplay
                {
                    ProductID = p.id,
                    ProductNo = p.product_no,
                    ProductName = p.product_name,
                    Category = p.category,
                    Quantity = p.quantity ?? 0m,   // 按实际类型调整
                    Price = p.price ?? 0m,
                    Plcae = p.place,
                    CreateTime = p.create_time,
                    UpdateTime = p.update_time
                }).ToList();

                ProductLists.Clear();
                foreach (var item in result) ProductLists.Add(item);
            }
        }

        private void ExecuteSearchCommand()
        {
            QueryData();
        }

        private void ExecuteResetCommand()
        {
            ProductSearch = string.Empty;
            CategorySearch = "全部分类";
            PlaceSearch = "全部位置";
            QueryData();
        }


        private void ExecuteAddProductCommand()
        {
            var win = new StockAdd
            {
                Owner = Application.Current.MainWindow
            };
            if( win.ShowDialog() == true)
            {
                QueryData();
            }
        }

        private void ExecuteEditCommand(StockDisplay item) 
        {
            if (item == null) return;

            var editVm = new StockEditViewModel(item);
            var editWin = new StockEdit();

            editWin.DataContext = editVm;
            editWin.Owner = Application.Current.MainWindow;

            if (editWin.ShowDialog() == true)
            {
                QueryData(); 
            }
        }

        private void ExecuteDeleteCommand(StockDisplay item)
        {
            if (item == null) return;

            var removeVm = new StockRemoveViewModel(item);
            var removeWin = new StockRemove();

            removeWin.DataContext = removeVm;
            removeWin.Owner = Application.Current.MainWindow;

            if (removeWin.ShowDialog() == true)
            {
                QueryData();
            }
        }

    }
}
