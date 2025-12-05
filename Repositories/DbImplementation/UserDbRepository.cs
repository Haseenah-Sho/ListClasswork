using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abc.Models.Entities;
using Abc.Repositories.Interfaces;
using MySql.Data.MySqlClient;

namespace Abc.Repositories.DbImplementation
{
    public class UserDbRepository : IUserRepository
    {
        public void Add(User user)
        {
            using(var con = new MySqlConnection(AppSettings.ConnectionString2))
            {
                var qry = $"insert into users(Email, Password, Role, CreatedBy, DateCreated, IsDeleted)" + 
                $"values('{user.Email}','{user.Password}','{user.Role}','{user.CreatedBy}','{user.DateCreated}','{user.IsDeleted}')";
                con.Open();
                MySqlCommand command =  new MySqlCommand(qry, con);
                command.ExecuteNonQuery();
            }
        }

        public User? GetUser(string email)
        {
            throw new NotImplementedException();
        }

        public ICollection<User> GetUsers()
        {
            throw new NotImplementedException();
        }

        public bool IsExist(string email)
        {
            throw new NotImplementedException();
        }
    }
}