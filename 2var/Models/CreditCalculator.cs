using System;

namespace _2var.Models
{
    public class CreditResult
    {
        public decimal MonthlyPayment { get; }
        public decimal Overpayment { get; }
        public bool IsValid { get; }
        public string ErrorMessage { get; }

        public CreditResult(decimal monthlyPayment, decimal overpayment)
        {
            MonthlyPayment = monthlyPayment;
            Overpayment = overpayment;
            IsValid = true;
            ErrorMessage = string.Empty;
        }

        public CreditResult(string errorMessage)
        {
            IsValid = false;
            ErrorMessage = errorMessage;
            MonthlyPayment = 0;
            Overpayment = 0;
        }
    }

    public static class CreditCalculator
    {
        public static CreditResult Calculate(decimal principal, decimal annualRate, int months)
        {
            if (principal <= 0) return new CreditResult("Сумма > 0");
            if (annualRate < 0) return new CreditResult("Ставка >= 0");
            if (months <= 0) return new CreditResult("Срок > 0");

            decimal monthlyRate = annualRate / 100m / 12m;
            decimal payment;

            if (monthlyRate == 0)
            {
                payment = principal / months;
            }
            else
            {
                double pow = Math.Pow((double)(1 + monthlyRate), months);
                payment = principal * monthlyRate * (decimal)pow / ((decimal)pow - 1);
            }

            return new CreditResult(payment, payment * months - principal);
        }
    }
}