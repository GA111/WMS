using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace WMS.Model
{
    public interface IRepository<T> where T : class
    {   
        //根据Id获取单挑数据
        T GetById(int id);

        //获取整张表所有数据
        IEnumerable<T> GetAll();

        //条件查询（如：Find(p => p.name == "苹果")）
        IEnumerable<T> Find(Expression<Func<T,bool>> predicate);

        //返回 IQueryable，允许在外部使用任意复杂的 LINQ 查询（分页、排序等）
        IQueryable<T> Query();

        // // 联表查询（如：GetWithInclude(p => p.id > 0, "Product", "UserInfo")）
        IEnumerable<T> GetWithInclude(Expression<Func<T, bool>> predicate, params string[] includePaths);

        // 添加单条数据
        void Add(T entity);

        // 批量添加
        void AddRange(IEnumerable<T> entities);

        // 删除单条数据           
        void Remove(T entity);

        // 批量删除
        void RemoveRange(IEnumerable<T> entities);

        // 更新数据
        void Update(T entity);
    }
}
