using CommonServiceLocator;
using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Ioc;
using WMS.View;


namespace WMS.ViewModel
{
    public class ViewModelLocator
    {
        
        public ViewModelLocator()
        {
            ServiceLocator.SetLocatorProvider(() => SimpleIoc.Default);
            
            
            
            
            SimpleIoc.Default.Register<MainViewModel>();
            SimpleIoc.Default.Register<LoginViewModel>();
            SimpleIoc.Default.Register<StockEntryViewModel>();
            SimpleIoc.Default.Register<StockOutViewModel>();
            SimpleIoc.Default.Register<CountProductViewModel>();
            SimpleIoc.Default.Register<StockManagementViewModel>();
            SimpleIoc.Default.Register<PersonViewModel>();
            SimpleIoc.Default.Register<StockAddViewModel>();
            SimpleIoc.Default.Register<StockRemoveViewModel>();
            SimpleIoc.Default.Register<StockEditViewModel>();
        }

        public MainViewModel Main
        {
            get
            {
                return ServiceLocator.Current.GetInstance<MainViewModel>();
            }
        }

        public LoginViewModel Login
        {
            get
            {
                return ServiceLocator.Current.GetInstance<LoginViewModel>();
            }
        }

        public StockEntryViewModel StockEntry
        {
            get
            {
                return ServiceLocator.Current.GetInstance<StockEntryViewModel>();
            }
        }

        public StockOutViewModel StockOut
        {
            get
            {
                return ServiceLocator.Current.GetInstance<StockOutViewModel>();
            }
        }

       
        public CountProductViewModel CountProduct
        {
            get
            {
                return ServiceLocator.Current.GetInstance<CountProductViewModel>();
            }
        }

        public StockManagementViewModel StockManagement
        {
            get
            {
                return ServiceLocator.Current.GetInstance<StockManagementViewModel>();
            }
        }

        public PersonViewModel Person
        {
            get
            {
                return ServiceLocator.Current.GetInstance<PersonViewModel>();
            }
        }

        public StockAddViewModel StockAdd
        {
            get
            {
                return ServiceLocator.Current.GetInstance<StockAddViewModel>();
            }
        }

        public StockRemoveViewModel StockRemove
        {
            get
            {
                return ServiceLocator.Current.GetInstance<StockRemoveViewModel>();
            }
        }

        public StockEditViewModel StockEdit
        {
            get
            {
                return ServiceLocator.Current.GetInstance<StockEditViewModel>();
            }
        }
        public static void Cleanup()
        {
            // TODO Clear the ViewModels
        }
    }
}