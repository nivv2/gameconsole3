using GameConsole.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameConsole.Pages
{
	internal class welcome: Screen
	{
		public welcome() : base("hello")
		{
		}
		public override void Show()
		{
			base.Show();
			string welcome = "welcome to game console";
			CenterText(welcome);
			CenterText("press any key to go to main menu");	
			Console.ReadKey();
			Screen menu = new MainMenu();
			menu.Show();


        }
	}
}
