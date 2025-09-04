using System.Data.Entity;
using Mobile_Operator.Models;

namespace Mobile_Operator
{
    public class EntityContext : DbContext
    {
        public EntityContext() : base("name=EntityContext")
        {
            // Инициализатор базы данных
            //Database.SetInitializer(new DataBaseInitializer());
            Database.SetInitializer<EntityContext>(null);

            // Отключаем lazy loading для избежания циклических ссылок
            this.Configuration.LazyLoadingEnabled = false;
            this.Configuration.ProxyCreationEnabled = false;
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Tariff> Tariffs { get; set; }
        public DbSet<Call> Calls { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Конфигурация модели
            base.OnModelCreating(modelBuilder);
        }
    }
}