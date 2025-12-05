using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abc.Dto;
using Abc.Models.Entities;
using Abc.Repositories.DbImplementation;
using Abc.Repositories.Interfaces;
using Abc.Services.Interfaces;

namespace Abc.Services.Implementations
{
    public class GuardianService : IGuardianService
    {
        IUserRepository userRepository = new UserDbRepository();
        IGuardianRepository guardianRepository= new GuardianDbRepository();
        public RegisterGuardianResponse? RegisterGuardian(RegisterGuardianRequest request)
        {
            var userExist = userRepository.IsExist(request.Email);
            if (userExist)
            {
                return null;
            }
            var pass = BCrypt.Net.BCrypt.HashPassword(request.Password);
            User user = new User(request.Email, pass, "app_guardian",request.Email);
            userRepository.Add(user);

            Guardian guardian = new Guardian(request.Name, request.Email, request.Email);
            guardianRepository.Add(guardian);

            return new RegisterGuardianResponse(guardian.Id, guardian.Name);

        }
    }
}