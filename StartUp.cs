using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using Serilog;

namespace Abc
{
    public class StartUp
    {
        public void Run()
        {
            CreateSchema();
            CreateTable(Querries.usertable);
            CreateTable(Querries.guardiantable);
            CreateTable(Querries.studenttable);
        }
        private void CreateSchema()
        {
            Log.Information("creating schema...");
            using(MySqlConnection con = new MySqlConnection(AppSettings.ConnectionString))
            {
                con.Open();
                MySqlCommand command = new MySqlCommand(Querries.schema, con);
                command.ExecuteNonQuery();
            }
        }

        private void CreateTable(string qry)
        {
            Log.Information("creating tables...");
            using(MySqlConnection con = new MySqlConnection(AppSettings.ConnectionString2))
            {
                con.Open();
                MySqlCommand command = new MySqlCommand(qry, con);
                command.ExecuteNonQuery();
            }
        }
    }
}