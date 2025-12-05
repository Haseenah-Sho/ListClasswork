using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abc.Models.Entities;

namespace Abc.Repositories.Interfaces
{
    public interface IUserRepository
    {
        void Add(User user);
        bool IsExist(string email);
        User? GetUser(string email);
        ICollection<User> GetUsers();
    }
}