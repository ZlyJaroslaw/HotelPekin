using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelPekin
{
    public class ItemService
    {
        private List<Item> Items {  get; set; }

        public ItemService() 
        {
            Items = new List<Item>();
        }

        internal ConsoleKeyInfo GuestsRegistrationView(MenuActionService actionService)
        {
            var GuestsMenu = actionService.GetMenuActionsByMenuName("Guests");
            for (int i = 0; i < GuestsMenu.Count; i++) 
            {
                Console.WriteLine($"{GuestsMenu[i].Id}. {GuestsMenu[i].Name}");
            }

            var operation = Console.ReadKey();
            return operation;
        }
    }
}
