using risk_managment_api.Models;
using risk_managment_api.Models.DTOs;

namespace risk_managment_api.Services.Interfaces
{
    public interface IAuthService
    {
        Task<User> LoginUser(LoginDTO loginData);
    }
}
