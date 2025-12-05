using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abc.Models.Entities;
using Abc.Repositories.Interfaces;
using MySql.Data.MySqlClient;

namespace Abc.Repositories.DbImplementation
{
    public class GuardianDbRepository : IGuardianRepository
    {
        public void Add(Guardian guardian)
        {
            using(var con = new MySqlConnection(AppSettings.ConnectionString2))
            {
                var qry = $"insert into guardians(Name,Email, CreatedBy, DateCreated, IsDeleted)" + 
                $"values('{guardian.Name}','{guardian.Email}','{guardian.CreatedBy}','{guardian.DateCreated}','{guardian.IsDeleted}')";
                con.Open();
                MySqlCommand command =  new MySqlCommand(qry, con);
                command.ExecuteNonQuery();
            }
        }

        public Guardian? GetGuardian(string email)
        {
            throw new NotImplementedException();
        }
    }
}