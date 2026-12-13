using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace WMS.Model
{
    public class Repository<T> : IRepository<T> where T : class
    {
        //作用：数据库连接，拿到数据库
        protected readonly cmsModel _db;
        //作用：拿到数据库中的表的数据
        protected readonly DbSet<T> _dbSet;

        //数据库连接
       public Repository(cmsModel db)
        {
            _db = db;
            _dbSet = _db.Set<T>();
        }

        public T GetById(int id)
        {
            return _dbSet.Find(id);
        }

        public IEnumerable<T> GetAll()
        {
            return _dbSet.ToList();
        }

        public IEnumerable<T> Find(Expression<Func<T, bool>> predicate)
        {
            return _dbSet.Where(predicate).ToList();
        }
        public IEnumerable<T> GetWithInclude(Expression<Func<T, bool>> predicate, params string[] includePaths)
        {
            IQueryable<T> query = _dbSet;
            // 遍历需要联表加载的导航属性（字符串形式）
            foreach (var path in includePaths)
            {
                query = query.Include(path); // EF6 的 Include 扩展方法
            }

            return query.Where(predicate).ToList();
        }

        public IQueryable<T> Query()
        {
            return _dbSet.AsQueryable();
        }


        public void Add(T entity)
        {
            _dbSet.Add(entity);
        }


        public void AddRange(IEnumerable<T> entities)
        {
            _dbSet.AddRange(entities);
        }


        public void Remove(T entity)
        {
            _dbSet.Remove(entity);
        }

        public void RemoveRange(IEnumerable<T> entities)
        {
           _dbSet.RemoveRange(entities);
        }

        //
        public void Update(T entity)
        {
            //把对象附加到 EF 的跟踪器中
            _dbSet.Attach(entity);
            //强行把状态设为“已修改”
            _db.Entry(entity).State = EntityState.Modified;
        }

    }
}
