using System;
using System.Collections.Generic;
using System.Linq;
using Mobile_Operator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;

namespace Mobile_Operator.Services
{
    public class MobileOperatorService
    {
        private readonly EntityContext _context;

        public MobileOperatorService(EntityContext context)
        {
            _context = context;
        }

        public void RegisterCall(int clientId, DateTime callDate, int duration,
               CallType type, string destination)
        {
            try
            {
                var tariff = _context.Tariffs.FirstOrDefault();
                var client = _context.Clients.Find(clientId);

                if (tariff == null || client == null)
                    throw new Exception("Тариф или клиент не найдены");

                decimal cost = CalculateCallCost(duration, type, tariff, client);

                var call = new Call
                {
                    ClientId = clientId,
                    CallDate = callDate,
                    Duration = duration,
                    Type = type,
                    Destination = destination,
                    Cost = cost,
                    PhoneNumber = client.PhoneNumber
                };

                client.Balance -= cost;

                // Проверяем, не ушел ли клиент в минус
                if (client.Balance < 0 && !client.HasDebt)
                {
                    client.HasDebt = true;
                    client.CreditMinutes = (int)tariff.CreditLimit;
                }

                _context.Calls.Add(call);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка регистрации звонка: {ex.Message}", ex);
            }
        }

        private decimal CalculateCallCost(int duration, CallType type, Tariff tariff, Client client)
        {
            if (type == CallType.International)
                return duration * tariff.InternationalRate;

            // Для местных звонков учитываем включенные минуты
            int remainingIncludedMinutes = GetRemainingIncludedMinutes(client);
            int minutesToPay = duration;

            if (remainingIncludedMinutes > 0)
            {
                int freeMinutes = Math.Min(duration, remainingIncludedMinutes);
                minutesToPay = Math.Max(0, duration - freeMinutes);
            }

            // Если есть долг и кредитные минуты
            if (minutesToPay > 0 && client.HasDebt && client.CreditMinutes > 0)
            {
                int creditMinutesUsed = Math.Min(minutesToPay, client.CreditMinutes);
                minutesToPay -= creditMinutesUsed;
                client.CreditMinutes -= creditMinutesUsed;
            }

            return minutesToPay * tariff.LocalRate;
        }

        private int GetRemainingIncludedMinutes(Client client)
        {
            try
            {
                var tariff = _context.Tariffs.FirstOrDefault();
                if (tariff == null) return 0;

                var currentMonth = DateTime.Now.Month;
                var currentYear = DateTime.Now.Year;

                var usedMinutes = _context.Calls
                    .Where(c => c.ClientId == client.Id &&
                               c.CallDate.Month == currentMonth &&
                               c.CallDate.Year == currentYear &&
                               c.Type == CallType.Local)
                    .Sum(c => (int?)c.Duration) ?? 0; // Исправление здесь!

                return Math.Max(0, tariff.IncludedMinutes - usedMinutes);
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public void RegisterPayment(int clientId, decimal amount, string description)
        {
            try
            {
                var client = _context.Clients.Find(clientId);
                if (client == null)
                    throw new Exception("Клиент не найден");

                var payment = new Payment
                {
                    ClientId = clientId,
                    PaymentDate = DateTime.Now,
                    Amount = amount,
                    Description = description
                };

                client.Balance += amount;

                // Проверяем, погашен ли долг
                if (client.Balance >= 0 && client.HasDebt)
                {
                    client.HasDebt = false;
                    client.CreditMinutes = 0;
                }

                _context.Payments.Add(payment);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка регистрации платежа: {ex.Message}", ex);
            }
        }

        public void ApplyMonthlyFee()
        {
            try
            {
                var tariff = _context.Tariffs.FirstOrDefault();
                if (tariff == null) return;

                var clients = _context.Clients.ToList();
                foreach (var client in clients)
                {
                    client.Balance -= tariff.MonthlyFee;

                    if (client.Balance < 0 && !client.HasDebt)
                    {
                        client.HasDebt = true;
                        client.CreditMinutes = (int)tariff.CreditLimit;
                    }
                }
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка применения абонплаты: {ex.Message}", ex);
            }
        }

        public List<Call> GetCallsReport(int clientId, int month, int year)
        {
            try
            {
                return _context.Calls
                    .Where(c => c.ClientId == clientId &&
                               c.CallDate.Month == month &&
                               c.CallDate.Year == year)
                    .OrderBy(c => c.CallDate)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения отчета: {ex.Message}", ex);
            }
        }

        public List<Payment> GetPaymentsReport(DateTime startDate, DateTime endDate)
        {
            try
            {
                return _context.Payments
                    .Include(p => p.Client) // Загружаем связанные данные клиента
                    .Where(p => p.PaymentDate >= startDate && p.PaymentDate <= endDate)
                    .OrderBy(p => p.PaymentDate)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения платежей: {ex.Message}", ex);
            }
        }
        ///  /// //// //
        public IEnumerable<Call> GetAllCalls()
        {
            try
            {
                return _context.Calls
                    .Include(c => c.Client)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения всех звонков: {ex.Message}", ex);
            }
        }

        public List<Client> GetDebtors()
        {
            try
            {
                return _context.Clients
                    .Where(c => c.HasDebt)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения должников: {ex.Message}", ex);
            }
        }

        public decimal GetClientDebt(int clientId)
        {
            try
            {
                var client = _context.Clients.Find(clientId);
                return client?.HasDebt == true ? Math.Abs(client.Balance) : 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения долга: {ex.Message}", ex);
            }
        }
    }
}