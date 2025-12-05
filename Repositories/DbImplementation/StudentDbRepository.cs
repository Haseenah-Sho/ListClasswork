using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abc.Models.Entities;
using Abc.Repositories.Interfaces;
using MySql.Data.MySqlClient;

namespace Abc.Repositories.DbImplementation
{
    public class StudentDbRepository : IStudentRepository
    {
        public void Add(Student student)
        {
            using(var con = new MySqlConnection(AppSettings.ConnectionString2))
            {
                var qry = $"insert into users(GuardianId, Name, Basic, CreatedBy, DateCreated, IsDeleted)" + 
                $"values('{student.GuardianId}','{student.Name}','{student.Basic}','{student.CreatedBy}','{student.DateCreated}','{student.IsDeleted}')";
                con.Open();
                MySqlCommand command =  new MySqlCommand(qry, con);
                command.ExecuteNonQuery();
            }
        }
    }
}