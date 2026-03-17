using Microsoft.AspNetCore.Identity;
using System.Net;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Urbancode.Authentication.API.Repositories;
using Urbancode.Authentication.Models.DomainModels;
using Urbancode.Authentication.Models.DTOs;

namespace Urbancode.Authentication.API.Services
{
    public class CredentialsService : ICredentialsService
    {
        private readonly ICredentialsRepository _credentialsRepository;
        private readonly IPasswordHasher<Credentials> _passwordHasher;
        public CredentialsService(ICredentialsRepository credentialsRepository, IPasswordHasher<Credentials> passwordHasher)
        {
            _credentialsRepository = credentialsRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<Credentials> GetCredentials(string email)
        {
            return await _credentialsRepository.GetCredentials(email);
        }

        public async Task<Credentials> GetCredentials(Guid userId)
        {
            return await _credentialsRepository.GetCredentials(userId);
        }

        public async Task<bool> ValidateCredentials(string email, string password)
        {
            if (!ValidateEmailFormat(email)) return false;

            var credentials = await _credentialsRepository.GetCredentials(email);
            if (credentials == null) throw new Exception($"User not found (email: {email})");

            var passwordValid = _passwordHasher.VerifyHashedPassword(credentials, credentials.PasswordHash, password);
            return passwordValid == PasswordVerificationResult.Success || passwordValid == PasswordVerificationResult.SuccessRehashNeeded;
        }

        public async Task<Guid> CreateCredentials(string email, string password)
        {
            if (!ValidateEmailFormat(email)) throw new Exception("Email format invalid");

            var credentials = new Credentials
            {
                Email = email,
                Active = true //For now mark as active, since it's invitation only. In the future I'll want to activate via email activation code
            };
            credentials.PasswordHash = _passwordHasher.HashPassword(credentials, password);

            var credentialsCreatoDto = credentials.ToCreateDTO();
            return await _credentialsRepository.CreateCredentials(credentialsCreatoDto);
        }

        public async Task UpdatePassword(Guid userId,  string password)
        {
            var credentials = await _credentialsRepository.GetCredentials(userId);
            credentials.PasswordHash = _passwordHasher.HashPassword(credentials, password);

            var credentialsUpdateDto = credentials.ToUpdateDTO();
            await _credentialsRepository.UpdateCredentials(userId, credentialsUpdateDto);
        }

        public async Task ChangeActivityStatus(Guid userId, bool active)
        {
            var credentials = await _credentialsRepository.GetCredentials(userId);

            var credentialsUpdateDto = credentials.ToUpdateDTO();
            credentialsUpdateDto.active = active;
            await _credentialsRepository.UpdateCredentials(userId, credentialsUpdateDto);
        }

        public async Task DeleteCredentials(Guid userId)
        {
            await _credentialsRepository.DeleteCredentials(userId);
        }

        private bool ValidateEmailFormat(string email)
        {
            var emailRegex = new Regex("(?:[a-z0-9!#$%&'*+\\x2f=?^_`\\x7b-\\x7d~\\x2d]+(?:\\.[a-z0-9!#$%&'*+\\x2f=?^_`\\x7b-\\x7d~\\x2d]+)*|\"(?:[\\x01-\\x08\\x0b\\x0c\\x0e-\\x1f\\x21\\x23-\\x5b\\x5d-\\x7f]|\\\\[\\x01-\\x09\\x0b\\x0c\\x0e-\\x7f])*\")@(?:(?:[a-z0-9](?:[a-z0-9\\x2d]*[a-z0-9])?\\.)+[a-z0-9](?:[a-z0-9\\x2d]*[a-z0-9])?|\\[(?:(?:(2(5[0-5]|[0-4][0-9])|1[0-9][0-9]|[1-9]?[0-9]))\\.){3}(?:(2(5[0-5]|[0-4][0-9])|1[0-9][0-9]|[1-9]?[0-9])|[a-z0-9\\x2d]*[a-z0-9]:(?:[\\x01-\\x08\\x0b\\x0c\\x0e-\\x1f\\x21-\\x5a\\x53-\\x7f]|\\\\[\\x01-\\x09\\x0b\\x0c\\x0e-\\x7f])+)\\])");
            return emailRegex.IsMatch(email);
        }
    }
}
