using System.Security.Cryptography;
using Urbancode.Authentication.API.Encoders;
using Urbancode.Authentication.API.Encryption;
using Urbancode.Authentication.API.Repositories;
using Urbancode.Authentication.Models.DomainModels;

namespace Urbancode.Authentication.API.Services
{
    public class OTPService : IOTPService
    {
        private readonly string _otpSecret;
        private readonly IOTPKeysRepository _otpKeysRepository;

        public OTPService(IConfiguration configuration, IOTPKeysRepository otpKeysRepository)
        {
            _otpSecret = configuration.GetSection("Keys:OTPSecret").Value;
            _otpKeysRepository = otpKeysRepository;
        }

        public async Task<bool> ValidateOTP(Guid userId, int otp)
        {
            var encryptedOTPKey = await _otpKeysRepository.GetEncryptedOTPKey(userId);
            var otpKey = DecryptOTPKey(encryptedOTPKey);

            var period = 30;
            var t0 = DateTime.UnixEpoch;
            var tRelative = DateTime.UtcNow - t0;
            var digits = 6;

            var periodCount = (int)Math.Floor(tRelative.TotalSeconds/period);

            // Grace window of 1 period each side
            var otpCurrent = GenerateOTP(otpKey, periodCount, digits);
            var otpPrevious = GenerateOTP(otpKey, periodCount - 1, digits);
            var otpNext = GenerateOTP(otpKey, periodCount + 1, digits);

            return otp == otpCurrent || otp == otpPrevious || otp == otpNext;
        }

        public async Task<string> CreateOTPSecret(Guid userId)
        {
            byte[] otpKeyBytes = new byte[20];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(otpKeyBytes);
            }

            string otpKeyStringBase32 = Base32Encoder.ToString(otpKeyBytes);
            var encryptedOTPKey = EncryptOTPKey(otpKeyStringBase32, userId);
            await _otpKeysRepository.CreateEncryptedOTPKey(encryptedOTPKey.ToCreateDTO());

            return otpKeyStringBase32;
        }

        public async Task DeleteOTPSecret(Guid userId)
        {
            var otpKey = await _otpKeysRepository.GetEncryptedOTPKey(userId);
            if (otpKey == null) throw new Exception($"Cannot delete OTP key as it does not exist (userId: {userId.ToString()})");
            await _otpKeysRepository.DeleteEncryptedOTPKey(userId);
        }

        private int GenerateOTP(string secret, int periodCount, int digits)
        {
            var secretBytes = Base32Encoder.ToBytes(secret);
            var hashingAlgorithm = new HMACSHA1(secretBytes);

            var periodCountBytes = BitConverter.GetBytes(periodCount);
            if (BitConverter.IsLittleEndian) Array.Reverse(periodCountBytes);

            var c = new byte[8];
            var startAt = c.Length - periodCountBytes.Length;
            Buffer.BlockCopy(periodCountBytes, 0, c, startAt, periodCountBytes.Length);
            var hmac_result = hashingAlgorithm.ComputeHash(c);

            int offset = hmac_result[19] & 0xf;
            int bin_code = (hmac_result[offset]  & 0x7f) << 24
               | (hmac_result[offset+1] & 0xff) << 16
               | (hmac_result[offset+2] & 0xff) <<  8
               | (hmac_result[offset+3] & 0xff);
            return (int)(bin_code % Math.Pow(10, digits));
        }

        private EncryptedOTPKey EncryptOTPKey(string otpKey, Guid userId)
        {
            var otpKeyEncryptionKey = Convert.FromBase64String(_otpSecret);

            byte[] iv = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(iv);
            }

            byte[] ciphertext = AES256Encryptor.Encrypt(otpKey, otpKeyEncryptionKey, iv);

            return new EncryptedOTPKey
            {
                UserId = userId,
                Hash = Base32Encoder.ToString(ciphertext),
                InitialisationVector = Base32Encoder.ToString(iv)
            };
        }

        private string DecryptOTPKey(EncryptedOTPKey encryptedOTPKey)
        {
            var otpKeyEncryptionKey = Convert.FromBase64String(_otpSecret);

            byte[] ciphertext = Base32Encoder.ToBytes(encryptedOTPKey.Hash);
            byte[] iv = Base32Encoder.ToBytes(encryptedOTPKey.InitialisationVector);

            return AES256Encryptor.Decrypt(ciphertext, otpKeyEncryptionKey, iv);
        }

    }
}
