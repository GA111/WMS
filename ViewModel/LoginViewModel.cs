using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows;
using WMS.Model;

namespace WMS.ViewModel
{
    public class LoginViewModel : ViewModelBase
    {
       
        private string _username;
        public string Username
        {
            get => _username;
            set => Set(ref _username, value);
        }

        private string _password;
        public string Password
        {
            get => _password;
            set => Set(ref _password, value);
        }

        private bool _rememberMe;
        public bool RememberMe
        {
            get => _rememberMe;
            set => Set(ref _rememberMe, value);
        }
       
        public ObservableCollection<string> Roles { get; } =
            new ObservableCollection<string> { "普通用户", "管理员" };

        private string _role;
        public string Role
        {
            get => _role;
            set => Set(ref _role, value);
        }

        //登录命令
        private RelayCommand<Window> loginCommand;
        public RelayCommand<Window> LoginCommand
        {
            get { return loginCommand; }
            set { loginCommand = value; }
        }
        public LoginViewModel() 
        {
            Username = Properties.Settings.Default.SavedUsername;
            Password = Properties.Settings.Default.SavedPassword;
            RememberMe = Properties.Settings.Default.RememberMe;
            Role = "普通用户";   // 默认选中角色

            loginCommand = new RelayCommand<Window>((arg) => {                                      
              
                if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
                {
                    MessageBox.Show("请输入账号和密码！");
                    return;
                }

                using (var uow = new UnitOfWork())
                {
                    // 账号 + 密码 + 角色 三者同时匹配才算登录成功
                    var user = uow.Repository<UserInfo>().Query()
                        .AsNoTracking()
                        .FirstOrDefault(u => u.username == Username && u.password == Password && u.role == Role);

                    if (user!=null)
                    {
                        //保存当前登录用户
                        GlobalContext.CurrentUser = user;

                        // 勾选记住密码
                        if (RememberMe)
                        {                           
                            Properties.Settings.Default.SavedUsername = Username;
                            Properties.Settings.Default.SavedPassword = Password;
                            Properties.Settings.Default.RememberMe = true;
                        }
                        // 未勾选记住密码
                        else
                        {
                            // 没勾选，清空
                            Properties.Settings.Default.SavedUsername = string.Empty;
                            Properties.Settings.Default.SavedPassword = string.Empty;
                            Properties.Settings.Default.RememberMe = false;
                        }
                        //保存到本地
                        Properties.Settings.Default.Save();

                       //跳转主页
                        MainWindow mainWindow = new MainWindow();
                        mainWindow.Show();
                        arg?.Close();
                    }
                    else
                    {
                        MessageBox.Show("登录错误！请重新输入账号密码，重新选择角色！");
                    }
                }                               
            });
        }
    }
}
