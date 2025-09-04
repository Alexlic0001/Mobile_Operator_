using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mobile_Operator.Models
{
    public class Tariff
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal LocalRate { get; set; }
        public decimal InternationalRate { get; set; }
        public decimal MonthlyFee { get; set; }
        public int IncludedMinutes { get; set; }
        public decimal CreditLimit { get; set; }
    }
}