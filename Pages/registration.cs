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
    internal class registration:Screen
    {

        public registration() : base("Registerstration")
        {
        }
        public override void Show()
        {
            base.Show();
            CenterText("Enter your credentials:");

            string name, username, password;
            Console.Write("\nname: ");
            name = Console.ReadLine();
            Console.Write("\nuserName: ");
            username = Console.ReadLine();
            Console.Write("\npassword: ");
            password = Console.ReadLine();
            Users newuser = new Users(name, username, password);
            if (UserList.Add(newuser))
            {
                CenterText("Successfully added to database, press any key to continue");
                CenterUserName(newuser.username);
                Console.ReadKey();
            }
            else
                while (true)
                {
                    Console.Write("\nuserName: ");
                    username = Console.ReadLine();
                    newuser = new Users(name, username, password);
                    if (UserList.Add(newuser))
                    {
                        CenterText("Successfully added to database, press any key to continue");
                        CenterUserName(newuser.username);
                        Console.ReadKey();
                        break;
                    }
                }

            Screen next = new MainMenu();
            next.Show();

        }

    }    
}
