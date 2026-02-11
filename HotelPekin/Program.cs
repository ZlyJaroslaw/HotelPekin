//using System.Security.Cryptography.X509Certificates;

namespace HotelPekin
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Hotel Pekin wita Cię w swoich skromnych progach.\n");
            Console.WriteLine("I'm going to ask you, what day is it today:");

            bool noTodayDate = true;

            DateEntryService dateEntryService = new DateEntryService();

            DateEntry todayDate = new DateEntry();


            int todayYear;
            int todayMonth;
            int todayDay;

            string noKitchenService = "I'm sorry. Kitchen is not working yet";
            string noEquipmentDataBase = "I'm sorry. Equipment database is not ready yet";
            string noBoilerRoom = "I'm sorry. Boiler room system is not implemented yet, and I doubt, if it will ever be ready.";


            while (noTodayDate)
            {
                Console.Write("Please enter Year: ");
                string todayYearFromString = Console.ReadLine();

                Int32.TryParse(todayYearFromString, out todayYear);
                Console.Write("Please enter Month: ");
                string todayMonthFromString = Console.ReadLine();

                Int32.TryParse(todayMonthFromString, out todayMonth);
                Console.Write("Please enter Day: ");
                string todayDayFromString = Console.ReadLine();

                Int32.TryParse(todayDayFromString, out todayDay);

                todayDate.Year = todayYear;
                todayDate.Month = todayMonth;
                todayDate.Day = todayDay;

                bool todayDateCorrect = dateEntryService.IsDateCorrect(todayDate);

                if (todayDateCorrect)
                {
                    noTodayDate = false;
                }
                else
                {
                    Console.WriteLine("Incorrect Date. Please enter correct date");
                }
            }
            

            Globals.TodayDate = todayDate;

            Console.WriteLine("Today is " + Globals.TodayDate.Year + "." + Globals.TodayDate.Month + "." + Globals.TodayDate.Day);

            //a remnant of the Polish-language version

            Console.WriteLine("W czym mogę służyć?");

            //Użytkownik zostanie przywitany
            //Wybierze se akcję
            ////1. Rejestracja gości
            ////2. Kuchnia
            ////3. Stan wyposażenia
            ////4. Kotłownia
            /////1a Zameldowanie gościa
            /////1b Wymeldowanie gościa
            /////1c Sprawdzenie listy gości
            //////1c Wypisać stan wybranego pokoju
            //////1d Znaleźć gościa
            //////1e Wypisać aktualny stan wszystkich pokoi
            //////1f Wypisać rezerwacje pokoi
            ////////1aA Poprosić o dane gościa
            ////////1aB Poprosić o numer pokoju
            ////////1aC Sprawdzić aktualną listę gości i przyszłą rezerwację i potwierdzić.
            ////////1bA Poprosić o wpisanie imienia i nazwiska
            ////////1bB Zapytać czy wymeldować teraz, czy o wybranej godzinie.
            ////////1c:1 Wybrać numer pokoju
            ////////1c:2 Zapytać czy wyświetlić całą historię meldunków
            ////////1c:3 Wypisać gości pasujących do wybranego filtra
            ////////1d:1 Poprosić o wpisanie imienia i nazwiska
            ////////1d:2 Wyświetlę wynik wyszukiwania
            ////////1e:1 Wypisać aktualnie zameldowanych gości we wszystkich pokojach
            ////////1f:1 Wypisać zarezerwowane i zajęte pokoje i terminy zwolnienia / rezerwacji
            /////2a Wyświetlić listę przepisów
            /////2b Zamówić przepis
            /////2c Dodać przepis
            /////2d Usunąć przepis
            /////2e Magazyn
            //////2bA Poprosić o numer przepisu
            //////2bB Sprawdzić stan magazynu i wyświetlić brakujące produkty
            //////2bC Zamówić produkty
            //////2cA Poprosić o nazwę przepisu
            //////2cB Poprosić o instrukcję przygotowania
            //////2cC Poprosić o listę produktów (do wybrania z magazynu) i ich ilość na porcję
            //////2dA Poprosić o numer przepisu
            //////2e:1 Znaleźć produkt i wyświetlić jego stan (i datę ważności) i miejsce przechowywania
            //////2e:2 Wyświetlić listę produktów tracących termin przydatności w wybranym terminie i produktów po terminie
            //////2e:3 Wyświetlić pełną listę magazynu
            //////2e:4 Przyjąć produkt na magazyn
            //////2e:5 Usunąć produkt z magazynu
            ///////2e:1A Poprosić o nazwę szukanego produktu
            ///////2e:2A Poprosić o datę
            ///////2e:4A Poprosić o nazwę produktu
            ///////2e:4B Poprosić o datę przydatności produktu
            ///////2e:4C Poprosić o wybranie jednostki miary produktu
            ///////2e:4D Poprosić o ilość przyjmowanego produktu
            ///////2e:4E Poprosić o podanie miejsca przechowywania (chłodnia lub numer pomieszczenia)
            ///////2e:5A Poprosić o numer produktu
            /////3a Wyświetlić wyposażenie
            /////3b Dodać wyposażenie
            /////3c Przenieść wyposażenie
            /////3d Oznaczyć jako uszkodzone/naprawione
            /////3e Usunąć element wyposażenia
            /////3a:1 Wyświetlić wg kategorii
            /////3a:2 Wyświetlić wg miejsca
            /////3a:3 Wyświetlić pełną listę wyposażenia
            /////3a:4 Wyświetlić uszkodzone wyposażenie
            /////3a:5 Wyświetlić wyposażenie przeniesione do konserwatora/ wysłane do warsztatu
            /////3a:6 Wyświetlić usunięte wyposażenie
            /////3a:3B - 6B Zapytać czy wyeksportować listę do pliku
            /////3a:7C opcjonalne: Wyczyścić listę usuniętych elementów wyposażenia
            /////3bA Poprosić o wybranie kategorii wyposażenia
            /////3bB Poprosić o nazwę elementu wyposażenia
            /////3bC Poprosić o datę wprowadzenia elementu
            /////3bD Poprosić o wybranie miejsca
            /////3bE Poprosić o wybranie statusu elementu
            /////3cA Poprosić o wybranie numeru elementu wyposażenia
            /////3cB Poprosić o wybranie miejsca docelowego
            /////3dA Poprosić o wybranie numeru elementu
            /////3dB Wyświetlić element wyposażenia
            //////3dC:1 Oznaczyć jako uszkodzony
            //////3dC:2 Oznaczyć jako przeniesiony do konserwatora
            //////3dC:3 Oznaczyć jako wysłany do warsztatu
            //////3dC:4 Oznaczyć jako naprawiony
            /////3dD Poprosić o datę przeniesienia do konserwatora/wysłania do warsztatu/naprawienia
            /////3eA Poprosić o numer usuwanego przedmiotu
            /////3eB Poprosić o datę usunięcia
            /////4a Standardowo odjąć dobową ilość spalania (brak automatyzacji)
            /////4b Podać nową ilość spalania dobowego
            /////4c Skorygować ilość spalonego paliwa dziś
            /////4d Wyświetlić ilość paliwa w magazynie
            /////4e Przyjąć paliwo na magazyn
            /////4f Zamówić paliwo
            /////4g Zamknąć lub otworzyć kotłownię
            //////4aA Podać ostatnią datę odjęcia
            //////4aB Poprosić o datę
            //////4aC Potwierdzić
            //////4bA Poprosić o nową ilość spalanego paliwa
            //////4bB Zapytać czy skorygować ilość spalonego paliwa dziś
            //////4dA Wyświetlić ilość paliwa
            //////4dB Wyświetlić datę ostatniej dostawy
            //////4eA Poprosić o podanie ilości paliwa
            //////4eB Poprosić o datę
            //////4fA Wyświetlić numer telefonu do składu opału i linki stron internetowych
            //////4gA Zablokować możliwość przyjęcia paliwa (wyświetlić informację) i zamówienia
            MenuActionService actionService = new MenuActionService();
            actionService = Initialize(actionService);


            var mainMenu = actionService.GetMenuActionsByMenuName("Main");

            HotelGuestService hotelGuestService = new HotelGuestService();
            HotelRomService hotelRoomService = new HotelRomService();
           
            hotelRoomService = MakeRoomList(hotelRoomService);

            bool comeBack = false;
            
            
            bool quitProgram = false;
            bool returnToMainMenu = false;

            // Start of Main menu loop

            while (quitProgram == false)
            {
                if (comeBack)
                {
                    Console.WriteLine("How can I serve You?");
                }
                else
                {
                    comeBack = true;
                }

                for (int i = 0; i < mainMenu.Count; i++)
                {
                    Console.WriteLine($"{mainMenu[i].Id}. {mainMenu[i].Name}");
                }

                var operation = Console.ReadKey();

                switch (operation.KeyChar)
                {
                    case '1':
                        while (returnToMainMenu == false)
                        {
                            Console.WriteLine();
                            returnToMainMenu = hotelGuestService.GuestsView(actionService, hotelRoomService);
                        }
                        break;
                    case '2':
                        {
                            Console.WriteLine();
                            Console.WriteLine(noKitchenService);
                        }
                        break;
                    case '3':
                        {
                            Console.WriteLine();
                            Console.WriteLine(noEquipmentDataBase);
                        }
                        break;
                    case '4':
                        {
                            Console.WriteLine();
                            Console.WriteLine(noBoilerRoom);
                        }
                        break;
                    case '5':
                        {
                            quitProgram = true;
                        }
                        break;
                    default:
                        Console.WriteLine("I'm afraid the action you entered doesn't exist");
                        break;
                }
                returnToMainMenu = false;
            }
            
            

        }
        private static MenuActionService Initialize(MenuActionService actionService)
        {
            actionService.AddNewAction(1, "Guests", "Main");
            actionService.AddNewAction(2, "Kitchen", "Main");
            actionService.AddNewAction(3, "Equipment", "Main");
            actionService.AddNewAction(4, "Boiler room", "Main");
            actionService.AddNewAction(5, "Quit", "Main");

            actionService.AddNewAction(1, "Sign in guest", "Guests");
            actionService.AddNewAction(2, "Sign out guest", "Guests");
            actionService.AddNewAction(3, "Check room reservation", "Guests");
            actionService.AddNewAction(4, "Search for a guest", "Guests");
            actionService.AddNewAction(5, "Check guests list", "Guests");
            actionService.AddNewAction(6, "Mark visit paid", "Guests");
            actionService.AddNewAction(0, "Return to main menu", "Guests");
            return actionService;
        }

        private static HotelRomService MakeRoomList(HotelRomService hotelRomService)
        {

            bool wC = false;
            int floor = 1;
            //number, amount, is a hotel room, has WC, floor
            hotelRomService.AddNewRoom(2, 2, true, wC, floor);
            hotelRomService.AddNewRoom(3, 1, true, wC, floor);
            hotelRomService.AddNewRoom(4, 2, true, wC, floor);
            hotelRomService.AddNewRoom(5, 2, true, wC, floor);
            hotelRomService.AddNewRoom(6, 4, true, wC, floor);
            hotelRomService.AddNewRoom(7, 4, true, wC, floor);
            hotelRomService.AddNewRoom(8, 0, false, wC, floor);
            hotelRomService.AddNewRoom(9, 0, false, wC, floor);
            hotelRomService.AddNewRoom(10, 0, false, wC, floor);
            wC = true;
            hotelRomService.AddNewRoom(11, 4, true, wC, floor);
            hotelRomService.AddNewRoom(12, 4, true, wC, floor);
            hotelRomService.AddNewRoom(13, 4, true, wC, floor);
            hotelRomService.AddNewRoom(14, 4, true, wC, floor);
            hotelRomService.AddNewRoom(15, 4, true, wC, floor);

            floor = 2;
            wC = false;
            hotelRomService.AddNewRoom(16, 4, true, wC, floor);
            hotelRomService.AddNewRoom(17, 4, true, wC, floor);
            hotelRomService.AddNewRoom(18, 4, true, wC, floor);
            hotelRomService.AddNewRoom(19, 4, true, wC, floor);
            hotelRomService.AddNewRoom(20, 4, true, wC, floor);
            hotelRomService.AddNewRoom(21, 4, true, wC, floor);
            hotelRomService.AddNewRoom(22, 0, false, wC, floor);
            hotelRomService.AddNewRoom(23, 0, false, wC, floor);
            hotelRomService.AddNewRoom(24, 0, false, wC, floor);
            wC = true;
            hotelRomService.AddNewRoom(25, 4, true, wC, floor);
            hotelRomService.AddNewRoom(26, 4, true, wC, floor);
            hotelRomService.AddNewRoom(27, 4, true, wC, floor);
            hotelRomService.AddNewRoom(28, 4, true, wC, floor);
            hotelRomService.AddNewRoom(29, 4, true, wC, floor);

            floor = 3;
            wC = false;
            hotelRomService.AddNewRoom(30, 4, true, wC, floor);
            hotelRomService.AddNewRoom(31, 4, true, wC, floor);
            hotelRomService.AddNewRoom(32, 4, true, wC, floor);
            hotelRomService.AddNewRoom(33, 4, true, wC, floor);
            hotelRomService.AddNewRoom(34, 4, true, wC, floor);
            hotelRomService.AddNewRoom(35, 4, true, wC, floor);
            hotelRomService.AddNewRoom(36, 0, false, wC, floor);
            hotelRomService.AddNewRoom(37, 0, false, wC, floor);
            hotelRomService.AddNewRoom(38, 0, false, wC, floor);
            wC = true;
            hotelRomService.AddNewRoom(39, 4, true, wC, floor);
            hotelRomService.AddNewRoom(40, 4, true, wC, floor);
            hotelRomService.AddNewRoom(41, 4, true, wC, floor);
            hotelRomService.AddNewRoom(42, 4, true, wC, floor);
            hotelRomService.AddNewRoom(43, 4, true, wC, floor);
            return hotelRomService;

        }

    }

    public static class Globals
    {
        public static DateEntry TodayDate { get; set; }
    }
}
