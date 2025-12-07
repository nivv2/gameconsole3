using GameConsole.Base;
using GameConsole.Data;
using GameConsole.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace GameConsole.Pages
{
    internal class login:Screen
    {
        public login() : base("Login")
        {
        }
        public override void Show()
        {
            base.Show();
            CenterText("Enter login credentials: ");
            Console.Write("\nuserName: ");
            string username = Console.ReadLine();
            Console.Write("\npassword: ");
            string password = Console.ReadLine();
            Users user = new Users("", username, password);
            while (true)
            {
                if (UserList.login(user))
                {
                    CenterText("Successfully logged in.");
                    CenterUserName(username);
                    Console.ReadKey();
                    break;
                }
                else
                {
                    CenterText("Something went wrong, try again.");
                    CenterText("Enter login credentials: ");
                    Console.Write("\nuserName: ");
                    username = Console.ReadLine();
                    Console.Write("\npassword: ");
                    password = Console.ReadLine();
                    user = new Users("", username, password);
                }
            }
            Screen next = new gamemenu();
            next.Show();
        }
    }
}
