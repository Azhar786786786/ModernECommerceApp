namespace ModernECommerceApp.Services
{
    public interface IOTPService
    {
        Task<string> GenerateOTPAsync(string phoneNumber);
        Task<bool> VerifyOTPAsync(string phoneNumber, string code);
    }
}
