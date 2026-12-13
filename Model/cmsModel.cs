using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace WMS.Model
{
    public partial class cmsModel : DbContext
    {
        static cmsModel()
        {
            // 数据库已由 SSMS 建好：禁止 Code First 初始化器建库 / 校验 __MigrationHistory
            Database.SetInitializer<cmsModel>(null);
        }

        public cmsModel()
            : base("name=cmsModel")
        {
        }

        public virtual DbSet<CheckRecord> CheckRecord { get; set; }
        public virtual DbSet<CheckRecordItem> CheckRecordItem { get; set; }
        public virtual DbSet<OutRecord> OutRecord { get; set; }
        public virtual DbSet<OutRecordItem> OutRecordItem { get; set; }
        public virtual DbSet<Product> Product { get; set; }
        public virtual DbSet<PutRecord> PutRecord { get; set; }
        public virtual DbSet<PutRecordItem> PutRecordItem { get; set; }
        public virtual DbSet<UserInfo> UserInfo { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // 只保留精度映射；导航属性已移除，关联一律通过标量外键列（handler/witness/check_id 等）操作
            modelBuilder.Entity<CheckRecordItem>()
                .Property(e => e.book_qty)
                .HasPrecision(10, 2);

            modelBuilder.Entity<CheckRecordItem>()
                .Property(e => e.real_qty)
                .HasPrecision(10, 2);

            modelBuilder.Entity<CheckRecordItem>()
                .Property(e => e.diff_qty)
                .HasPrecision(10, 2);

            modelBuilder.Entity<OutRecordItem>()
                .Property(e => e.out_quantity)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Product>()
                .Property(e => e.quantity)
                .HasPrecision(10, 2);

            modelBuilder.Entity<PutRecordItem>()
                .Property(e => e.put_quantity)
                .HasPrecision(10, 2);

            // 不依赖约定生成复数表名（[Table] 特性已显式指定，双保险）
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
        }
    }
}
