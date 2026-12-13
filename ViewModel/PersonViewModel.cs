using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;
using WMS.Model;
using GalaSoft.MvvmLight.Command;
using WMS.View;

namespace WMS.ViewModel
{
    public class PersonViewModel : ViewModelBase
    {

        private string _username;
        public string Username
        {
            get => _username;
            set => Set(ref _username, value);
        }

        private string _realName;
        public string RealName
        {
            get => _realName;
            set => Set(ref _realName, value);
        }

        private string _password;
        public string Password
        {
            get => _password;
            set => Set(ref _password, value);
        }

        public ICommand SaveCommand { get; }

        public PersonViewModel()
        {
            SaveCommand = new RelayCommand(ExecuteSaveCommand);
            LoadData();
        }

        private void LoadData()
        {       
            Username = GlobalContext.CurrentUser.username;
            RealName = GlobalContext.CurrentUser.real_name;
            Password = GlobalContext.CurrentUser.password;
        }

        private void ExecuteSaveCommand()
        {         
      
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(RealName))
            {
                MessageBox.Show("账号和真实姓名不能为空", "提示");
                return;
            }
            if (string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("密码不能为空", "提示");
                return;
            }
     
            try
            {
                using (var uow = new UnitOfWork())
                {
                    var repo = uow.Repository<UserInfo>();
                    int currentId = GlobalContext.CurrentUser.id; // 获取当前登录用户的ID

                    // 账号唯一性检查
                    if (repo.Query().Any(u => u.username == Username.Trim() && u.id != currentId))
                    {
                        MessageBox.Show("该账号已被其他用户使用，请换一个", "提示");
                        return;
                    }

                    // 从数据库中查出最新数据
                    var entity = repo.Query().FirstOrDefault(u => u.id == currentId);
                    if (entity == null)
                    {
                        MessageBox.Show("当前用户不存在，可能已被管理员删除", "提示");
                        return;
                    }

                    
                    entity.username = Username.Trim();
                    entity.real_name = RealName.Trim();

                    
                    if (entity.password != Password)
                    {
                        entity.password = Password;
                        
                    }
                               

                    var affected = uow.Complete();
                    if (affected <= 0)
                    {
                        MessageBox.Show("保存失败：数据未发生改变", "提示");
                        return;
                    }
                    
                    GlobalContext.CurrentUser.username = entity.username;
                    GlobalContext.CurrentUser.real_name = entity.real_name;
                    GlobalContext.CurrentUser.password = entity.password;                 
                }

                MessageBox.Show("个人信息修改成功", "提示");

                var loginWindow = new LoginWindow(); 
                loginWindow.Show();

                // 清空全局登录状态
                GlobalContext.CurrentUser = null;

                // 关闭当前的 MainWindow 以及所有其他主界面窗口              
                foreach (Window window in Application.Current.Windows)
                {
                    // 排除刚刚打开的登录窗口，关闭其他的主程序窗口
                    if (window != loginWindow)
                    {
                        window.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("保存失败：" + ex.Message, "错误");
            }
        }
    }

}

