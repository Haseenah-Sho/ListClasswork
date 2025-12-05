using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abc.Context;
using Abc.Dto;
using Abc.Repositories.DbImplementation;
using Abc.Repositories.Interfaces;
using Abc.Services.Interfaces;

namespace Abc.Services.Implementations
{
    public class UserService : IUserService
    {
        IUserRepository userRepository = new UserDbRepository();
        public LoginResponse? Login(LoginRequest request)
        {
            var userExist = userRepository.GetUser(request.Email);
            if (userExist == null)
            {
                return null;
            }
            if(BCrypt.Net.BCrypt.Verify(request.Password, userExist.Password))
            {
                return null;
            }
            AbcContext.CurrentUserEmail = request.Email;
            return new LoginResponse(userExist.Id, userExist.Email, userExist.Role);
        }
    }
}