using System;
using System.ComponentModel.DataAnnotations;

namespace Mobile_Operator.Models
{
    public class Call
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public virtual Client Client { get; set; }
        public DateTime CallDate { get; set; }
        public string PhoneNumber { get; set; }
        public int? Duration { get; set; } // в минутах
        public CallType Type { get; set; } // Добавьте это свойство
        public string Destination { get; set; } // Добавьте это свойство
        public decimal? Cost { get; set; }
    }

    public enum CallType
    {
        Local,
        International
    }
}
