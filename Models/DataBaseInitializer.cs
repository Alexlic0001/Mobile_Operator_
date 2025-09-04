using System.Data.Entity;

namespace Mobile_Operator.Models
{
    public class DataBaseInitializer : DropCreateDatabaseIfModelChanges<EntityContext>
    {
        protected override void Seed(EntityContext context)
        {
            // Тарифы
            var tariff = new Tariff
            {
                Name = "Стандартный",
                LocalRate = 0.5m,
                InternationalRate = 2.0m,
                MonthlyFee = 100m,
                IncludedMinutes = 100,
                CreditLimit = 50
            };
            context.Tariffs.Add(tariff);

            // Клиенты
            context.Clients.AddRange(new[]
            {
                new Client { Name = "Иван Иванов", PhoneNumber = "+79161234567", Balance = 200m, TariffId = tariff.Id },
                new Client { Name = "Петр Петров", PhoneNumber = "+79169876543", Balance = 50m, HasDebt = true, TariffId = tariff.Id },
                new Client { Name = "Мария Сидорова", PhoneNumber = "+79165544332", Balance = 300m, TariffId = tariff.Id }
            });

            context.SaveChanges();
        }
    }
}
