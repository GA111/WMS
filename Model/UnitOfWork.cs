using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WMS.Model
{
    
    public class UnitOfWork : IDisposable           // 继承 IDisposable 以支持 using 语法自动释放数据库连接
    {

        private readonly cmsModel _db;

        // 缓存已创建的 Repository 实例，避免重复创建
        private Dictionary<string, object> _repositories;

        public UnitOfWork() {
            _db = new cmsModel();
        } 

        public IRepository<T> Repository<T>() where T : class
        {
            if(_repositories == null)
            {
                _repositories = new Dictionary<string, object>();
            }

            var type = typeof(T).Name;

            if (!_repositories.ContainsKey(type))
            {
                var repositoryType = typeof(Repository<>);
                // 利用反射动态创建 Repository<T> 实例
                var repositoryInstance = Activator.CreateInstance(repositoryType.MakeGenericType(typeof(T)), _db);
                _repositories.Add(type, repositoryInstance);
            }

            return (IRepository<T>)_repositories[type];
        }

        // 统一提交保存
        public int Complete()
        {
            return _db.SaveChanges();
        }
        public void Dispose()
        {
            _db.Dispose();
        }
    }
}
