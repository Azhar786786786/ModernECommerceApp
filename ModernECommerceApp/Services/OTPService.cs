
using Microsoft.EntityFrameworkCore;
using ModernECommerceApp.Data;
using ModernECommerceApp.Models;

namespace ModernECommerceApp.Services
{
    public class OTPService : IOTPService
    {
        private readonly ApplicationDbContext _context;
        private readonly Random _random = new Random();

        public OTPService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<string> GenerateOTPAsync(string phoneNumber)
        {
            //In a real application, we would integrate with Twilio API here
            //For now, we will generate a random 6-digit code and store it

            var code = _random.Next(100000, 999999).ToString();

            //Remove any existing OTP for this phone number
            var existingOtps = await _context.OTPs
                                    .Where(o => o.PhoneNumber == phoneNumber && !o.IsUsed && o.ExpiresAt > DateTime.UtcNow)
                                    .ToListAsync();

            _context.OTPs.RemoveRange(existingOtps);

            //Create new OTP
            var otp = new OTP
            {
                PhoneNumber = phoneNumber,
                Code = code,
                GeneratedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(10) // OTP expires in 10 minutes
            };

            _context.OTPs.Add(otp);
            await _context.SaveChangesAsync();

            //TODO : Integrate with Twilio API to send SMS
            //await _twilioService.SendSMSAsync(phoneNumber, $"Your OTP code is : {code}");

            Console.WriteLine($"OTP for {phoneNumber} : {code}"); //for development purposes
            return code;
        }

        public async Task<bool> VerifyOTPAsync(string phoneNumber, string code)
        {
            var otp = await _context.OTPs
                            .FirstOrDefaultAsync(o => o.PhoneNumber == phoneNumber && o.Code == code && !o.IsUsed && o.ExpiresAt > DateTime.UtcNow);
            if (otp != null)
            {
                otp.IsUsed = true;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
