using System;
using System.Collections.Generic;
using System.Text;

namespace _1var.Models
{
    /// <summary>
    /// доменная логика конвертации валюты
    /// </summary>
    public sealed class CurrencyConverter
    {
        public const decimal MinAmount = 0m;
        public const decimal MinRate = 0m;
        public const decimal MinFeePercent = 0m;
        private const decimal PercentBase = 100m;

        /// <summary>
        /// проверяет входные данные и возвращает результат конвертации
        /// </summary>
        public CurrencyConversionResult Convert(decimal amount, decimal rate, decimal feePercent)
        {
            var error = Validate(amount, rate, feePercent);
            if (error != null)
                return CurrencyConversionResult.Failure(error);

            var gross = amount * rate;
            var feeAmount = gross * feePercent / PercentBase;
            var total = gross - feeAmount;

            return CurrencyConversionResult.Success(feeAmount, total);
        }

        /// <summary>
        /// возвращает текст ошибки или null, если данные правильные
        /// </summary>
        public static string? Validate(decimal amount, decimal rate, decimal feePercent)
        {
            if (amount < MinAmount) return "Сумма >= 0";
            if (rate <= MinRate) return "Курс > 0";
            if (feePercent < MinFeePercent) return "Комиссия >= 0";
            return null;
        }
    }

    /// <summary>
    /// результат конвертации
    /// </summary>
    public sealed class CurrencyConversionResult
    {
        public bool IsSuccess { get; }
        public string? ErrorMessage { get; }
        public decimal FeeAmount { get; }
        public decimal Total { get; }

        private CurrencyConversionResult(bool isSuccess, string? error, decimal fee, decimal total)
        {
            IsSuccess = isSuccess;
            ErrorMessage = error;
            FeeAmount = fee;
            Total = total;
        }

        public static CurrencyConversionResult Success(decimal fee, decimal total) =>
            new(true, null, fee, total);

        public static CurrencyConversionResult Failure(string error) =>
            new(false, error, 0m, 0m);
    }
}

