using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abc.Dto;
using Abc.Services.Implementations;
using Abc.Services.Interfaces;

namespace Abc.Menu
{
    public class Main
    {
        IUserService userService = new UserService();
        IGuardianService guardianService= new GuardianService();
        public void Start()
        {
            Console.WriteLine("1. Register\n2. Register Student\n3. Login\n4. Exit");
            string input = Console.ReadLine();
            if(input == "1")
            {
                RegisterGuardianMenu();
                Start();
            }
            else if(input == "2")
            {
                
            }
            else if(input == "3")
            {
                LoginMenu();
            }
            else if (input == "4")
            {
                Console.WriteLine("Thanks");
            }
            else
            {
                Start();
            }
        }

        public void RegisterGuardianMenu()
        {
            Console.Write("Email: ");
            string email = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();
            Console.Write("Name: ");
            string name = Console.ReadLine();
            var request = new RegisterGuardianRequest(email, password, name);
            var response = guardianService.RegisterGuardian(request);
            if(response is null)
            {
                Console.WriteLine("registration failed");
                
            }
            else
            {
                Console.WriteLine("registration successful");
                
            }

        }

        public void RegisterStudentMenu()
        {
            Console.Write("Email: ");
            string email = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();
            Console.Write("Name: ");
            string name = Console.ReadLine();
        }

        public void LoginMenu()
        {
            Console.Write("Email: ");
            string email = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();

            var request = new LoginRequest(email, password);

            var response = userService.Login(request);
            if(response is null)
            {
                Console.WriteLine("login failed");
                Start();
            }
            else
            {
                Console.WriteLine("login successful");
                Start();
            }

        }
    }
}