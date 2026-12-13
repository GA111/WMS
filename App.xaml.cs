using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using WMS.Model;

namespace WMS
{
   
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // 后台预热 EF：把首次查询的「加载程序集 + 构建模型 + 生成映射视图」提前到启动时完成。
            // 用户输入账号密码的几秒正好覆盖预热，点登录时直接走 0.14 秒的快路径。
            Task.Run(() =>
            {
                try
                {
                    using (var db = new cmsModel())
                    {
                        db.Set<UserInfo>().AsNoTracking().Take(1).Load();
                    }
                }
                catch
                {
                    // 预热失败不影响启动；登录时会自然触发初始化并抛出真实错误，不掩盖问题。
                }
            });
        }
    }
}
