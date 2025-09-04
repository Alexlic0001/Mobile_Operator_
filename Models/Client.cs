using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Mobile_Operator.Models
{
    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public decimal Balance { get; set; }
        public bool HasDebt { get; set; }
        public int TariffId { get; set; }
        public virtual Tariff Tariff { get; set; }
        public int CreditMinutes { get; set; } // Добавьте это свойство

        public Client Clone()
        {
            return new Client
            {
                Id = this.Id,
                Name = this.Name,
                PhoneNumber = this.PhoneNumber,
                Balance = this.Balance,
                HasDebt = this.HasDebt,
                TariffId = this.TariffId,
                CreditMinutes = this.CreditMinutes
            };
        }
    }
}
