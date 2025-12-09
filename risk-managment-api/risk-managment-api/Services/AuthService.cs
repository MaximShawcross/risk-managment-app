using Microsoft.EntityFrameworkCore;
using risk_managment_api.Data;
using risk_managment_api.Models.DTOs;
using risk_managment_api.Models;
using risk_managment_api.Services.Interfaces;

namespace risk_managment_api.Services
{
    public class AuthService : IAuthService
    {
        private readonly RiskDbContext _context;

        public AuthService(RiskDbContext context)
        {
            _context = context;
        }

        public async Task<User> LoginUser(LoginDTO loginData)
        {
            User user = await ValidateUserCredentials(loginData.Email, loginData.Password);
            return user;
        } 

        private async Task<User> ValidateUserCredentials(string email, string password)
        {
            // Check if user with provided email and password exists
            User user = await _context.Users.SingleAsync(u => u.Email == email && u.Password == password)
                ?? throw new Exception("Provided email and/or password has been wrong");

            return user;
        }
    }
}
