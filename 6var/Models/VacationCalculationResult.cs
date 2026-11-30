namespace _6var.Models
{
    public class VacationCalculationResult
    {
        public bool IsSuccess { get; }
        public decimal Gross { get; }
        public decimal Net { get; }
        public string ErrorMessage { get; }

        private VacationCalculationResult(bool success, decimal gross, decimal net, string error)
        {
            IsSuccess = success;
            Gross = gross;
            Net = net;
            ErrorMessage = error;
        }

        public static VacationCalculationResult Success(decimal gross, decimal net)
            => new VacationCalculationResult(true, gross, net, null);

        public static VacationCalculationResult Error(string message)
            => new VacationCalculationResult(false, 0m, 0m, message);
    }
}