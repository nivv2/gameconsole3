using GameConsole.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameConsole.Pages
{
    internal class MainMenu:MenuScreen
    {
        public MainMenu() : base("main menu")
        {
            Add(new MenuItem("Registration", new registration()));
            Add(new MenuItem("Log in", new login()));

        }
    }
}
