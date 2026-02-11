using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelPekin
{
    internal class HotelGuestService
    {
        public List<HotelGuest> HotelGuests {  get; set; }
        public int LastId { get; set; }
        public HotelGuestService() 
        {
            HotelGuests = new List<HotelGuest>();
            int LastId = 0;
        }

        public void AddNewGuest(HotelRomService roomService)
        {
            LastId = LastId + 1;
            HotelGuest hotelGuest = new HotelGuest();

            Console.Write("Please enter new guest name: ");
            string guestName = Console.ReadLine();
            Console.Write("Please enter guest's PESEL number: ");
            string guestPesel = Console.ReadLine();
            Console.Write("Please enter guest's home address: ");
            string guestAdress = Console.ReadLine();

            Console.WriteLine("Please enter check-in date:\n");
            Console.Write(" year: ");
            var checkInYearFromString = Console.ReadLine();
            int checkInYear;
            Int32.TryParse(checkInYearFromString, out checkInYear);
            Console.Write(" month: ");
            var checkInMonthFromString = Console.ReadLine();
            int checkInMonth;
            Int32.TryParse(checkInMonthFromString, out checkInMonth);
            Console.Write(" day: ");
            var checkInDayFromString = Console.ReadLine();
            int checkInDay;
            Int32.TryParse(checkInDayFromString, out checkInDay);

            Console.WriteLine("Please enter check-out date:\n");
            Console.Write(" year: ");
            var checkOutYearFromString = Console.ReadLine();
            int checkOutYear;
            Int32.TryParse(checkOutYearFromString, out checkOutYear);
            Console.Write(" month: ");
            var checkOutMonthFromString = Console.ReadLine();
            int checkOutMonth;
            Int32.TryParse(checkOutMonthFromString, out checkOutMonth);
            Console.Write(" day: ");
            var checkOutDayFromString = Console.ReadLine();
            int checkOutDay;
            Int32.TryParse(checkOutDayFromString, out checkOutDay);

            DateEntry checkInDate = new DateEntry();
            DateEntry checkOutDate = new DateEntry();
            checkInDate.Year = checkInYear;
            checkInDate.Month = checkInMonth;
            checkInDate.Day = checkInDay;
            checkOutDate.Year = checkOutYear;
            checkOutDate.Month = checkOutMonth;
            checkOutDate.Day = checkOutDay;
            
            DateEntryService guestDateService = new DateEntryService();

            bool checkOutDateCorrect = guestDateService.IsDateCorrect(checkOutDate);
            bool checkInDateCorrect = guestDateService.IsDateCorrect(checkInDate);

            bool datesOrderCorrect = guestDateService.CheckDatesOrder(checkInDate, checkOutDate);

            bool entryCorrect = checkInDateCorrect && checkOutDateCorrect && datesOrderCorrect;

            if ((! checkOutDateCorrect) || (! checkInDateCorrect))
            {
                Console.WriteLine("Error: Incorrect Check In or Check Out date!");
                return;
            }

            if (! datesOrderCorrect)
            {
                Console.WriteLine("Error: Check out date is earlier than Check in date!");
                return;
            }
            Console.WriteLine("Do you want to see room reservation? (Y/N)");

            var seeRoomsKey = Console.ReadKey();

            Console.WriteLine();

            switch (seeRoomsKey.KeyChar)
            {
                case 'y' or 'Y':
                    Console.WriteLine("Rooms list: ");
                    ShowRoom(roomService);
                    break;
            }

            Console.WriteLine("Please enter room number you want to check in to: ");

            var roomNumberFromString = Console.ReadLine();
            int roomNumber;
            Int32.TryParse(roomNumberFromString, out roomNumber);

            bool wholeRoom = false;
            Console.Write("Do you want to reserve whole room for the guest? (Y/N) ");
            var wholeRoomKey = Console.ReadKey();
            Console.WriteLine();

            switch (wholeRoomKey.KeyChar)
            {
                case 'y' or 'Y':
                    wholeRoom = true;
                    break;
            }

            bool roomPlace = RoomPlaceCheck(roomNumber, checkInDate, checkOutDate, wholeRoom, guestDateService);

            if (!roomPlace)
            {
                return;
            }

            bool paid = false;
            Console.Write("Is the visit already paid? (Y/N) ");
            var paidKey = Console.ReadKey();
            Console.WriteLine();

            switch (paidKey.KeyChar)
            {
                case 'y' or 'Y':
                    paid = true;
                    break;
            }

            hotelGuest.Name = guestName;
            hotelGuest.Pesel = guestPesel;
            hotelGuest.HomeAddress = guestAdress;
            hotelGuest.CheckInDate = checkInDate;
            hotelGuest.CheckOutDate = checkOutDate;
            hotelGuest.Id = LastId;
            hotelGuest.HotelRoomNumber = roomNumber;
            hotelGuest.Paid = paid;
            hotelGuest.WholeRoomReserved = wholeRoom;
            hotelGuest.Active = true;
            hotelGuest.Cancelled = false;

            if (entryCorrect)
            {
                HotelGuests.Add(hotelGuest);
            }
            else
            {
                Console.WriteLine("\nSome elements were incorrect. Guest was not added to system");
            }
            

        }

        private bool RoomPlaceCheck(int roomNumber, DateEntry checkInDate, DateEntry checkOutDate, bool wholeRoom, DateEntryService dateEntryService)
        {
            HotelRomService hotelRoomService = new HotelRomService();
            List<HotelRoom> roomList = hotelRoomService.MakeRoomList();
            HotelRoom room = hotelRoomService.ExportRoom(roomNumber,roomList);
            bool anotherGuestWholeRoom = false;
            

            List<HotelGuest> guestsToShow = new List<HotelGuest>();

            List<HotelGuest> guestsToExclude = new List<HotelGuest>();

            if (room == null)
            {
                Console.WriteLine("I'm sorry, we don't have room with this number. Existing rooms have numbers between 2 and 43.");
                return false;
            }

            bool isRoom = room.IsRoom;
            

            if (!isRoom)
            {
                string notLivingRoomDescription = hotelRoomService.PublicRoomDescription(roomNumber);
                Console.WriteLine("I'm sorry, room " + roomNumber + " is not living room. It's a " + notLivingRoomDescription + ". Choose another one.");
                return false;
            }

            foreach (HotelGuest hotelGuest in HotelGuests)
            {
                if (hotelGuest.Active)
                {
                    if (hotelGuest.HotelRoomNumber == roomNumber)
                    {
                        //For testing
                        //Console.WriteLine("Checking guest " + hotelGuest.Name);

                        bool roomOccupied = dateEntryService.checkTimePeriodsOverlap(checkInDate, checkOutDate, hotelGuest.CheckInDate, hotelGuest.CheckOutDate);
                        if (roomOccupied)
                        {
                            guestsToShow.Add(hotelGuest);
                            //Console.WriteLine("Added Guest: " + hotelGuest.Name);
                            if (hotelGuest.WholeRoomReserved)
                            {
                                anotherGuestWholeRoom = true;
                            }
                        }
                    }
                }
            }

            if (guestsToShow.Count > 0)
            {
                Console.WriteLine("The following guests occupy hotel rooms in requested days:\n");
                foreach (HotelGuest guestToShow in guestsToShow)
                {
                    ShowGuest(guestToShow);
                }

                if ((wholeRoom) || (anotherGuestWholeRoom))
                {
                    return false;
                }
            }
            else
            {
                Console.WriteLine("Your room is free in requested days");
                return true;
            }

            Console.WriteLine("");

            // When room is not empty in requested period of time:

            //bool guestsVisitPeriodsOverlap;

            if (guestsToShow.Count >= room.Amount)
            {
                Console.WriteLine("There might be full room on some days at the selected time. We don't recommend to check into this room. Do you want to check in anyway?");

                var checkInAnyway = Console.ReadKey();
                Console.WriteLine();
                switch (checkInAnyway.KeyChar)
                {
                    case 'y' or 'Y':
                        return true;
                        break;
                    default:
                        return false;
                        break;

                }
            }
            else
            {
                return true;
            }
            Console.WriteLine("You're not supposed to see this message. Anyway something went wrong and I won't let You check into this room in requested time. Have good luck next time.");
            return false;
        }


        public void CheckOutGuest()
        {
            DateEntryService guestDateEntryService = new DateEntryService();
            bool dateEntryCorrect = false;
            bool dateAfterToday = false;

            Console.Write("Please enter guests Id, you want to check-out or cancel visit: ");
            var idFromString = Console.ReadLine();
            int id;
            Int32.TryParse(idFromString, out id);

            bool guestIdCorrect = FindGuestWithId(id);

            if (!guestIdCorrect)
            {
                return;
            }

            Console.Write("Do you want to cancel visit? (Y/N)");
            var cancelVisit = Console.ReadKey();
            Console.WriteLine();

            switch (cancelVisit.KeyChar)
            {
                case 'y' or 'Y':
                    for (int i = 0; i < HotelGuests.Count; i++)
                    {
                        if (HotelGuests[i].Id == id)
                        {
                            HotelGuests[i].Cancelled = true;
                            HotelGuests[i].Active = false;
                        }
                    }
                    
                    break;
                default:
                    Console.WriteLine("Please enter check-out date:\n");
                    Console.Write(" year: ");
                    var checkOutYearFromString = Console.ReadLine();
                    int checkOutYear;
                    Int32.TryParse(checkOutYearFromString, out checkOutYear);
                    Console.Write(" month: ");
                    var checkOutMonthFromString = Console.ReadLine();
                    int checkOutMonth;
                    Int32.TryParse(checkOutMonthFromString, out checkOutMonth);
                    Console.Write(" day: ");
                    var checkOutDayFromString = Console.ReadLine();
                    int checkOutDay;
                    Int32.TryParse(checkOutDayFromString, out checkOutDay);

                    DateEntry checkOutDate = new DateEntry();
                    checkOutDate.Year = checkOutYear;
                    checkOutDate.Month = checkOutMonth;
                    checkOutDate.Day = checkOutDay;

                    dateEntryCorrect = guestDateEntryService.IsDateCorrect(checkOutDate);
                    dateAfterToday = guestDateEntryService.CheckDatesOrder(Globals.TodayDate, checkOutDate);

                    if (!dateEntryCorrect)
                    {
                        Console.WriteLine("Date was incorrect. Nothing done.");
                        break;
                    }

                    for (int i = 0; i < HotelGuests.Count; i++)
                    {
                        if (HotelGuests[i].Id == id)
                        {
                            if (!dateAfterToday)
                            {
                                HotelGuests[i].Active = false;
                            }
                            HotelGuests[i].CheckOutDate = checkOutDate;
                        }
                    }

                    break;
            }

            
        }


        private void ListAllGuests()
        {
            foreach (HotelGuest hotelGuest in HotelGuests)
            {
                if (hotelGuest.Active == true)
                {
                    ShowGuest(hotelGuest);
                }
            }
        }

        public void MarkVisitPaid()
        {
            Console.WriteLine("Marking visit paid:");
            Console.WriteLine();
            Console.Write("Please enter guests Id: ");
            var idFromString = Console.ReadLine();
            int id;
            Int32.TryParse(idFromString, out id);

            bool guestIdCorrect = FindGuestWithId(id);

            if (!guestIdCorrect)
            {
                return;
            }

            for (int i = 0;i < HotelGuests.Count;i++)
            {
                if (HotelGuests[i].Id  == id)
                {
                    if (HotelGuests[i].Paid == false)
                    {
                        HotelGuests[i].Paid = true;
                        if (HotelGuests[i].Paid == true)
                        {
                            Console.WriteLine("This visit is now marked PAID");
                        }
                        else
                        {
                            Console.WriteLine("Error updating guests database!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("This guest has visit already marked as paid!");
                    }
                    
                }
            }
        }


        public bool FindGuestWithId(int id)
        {
            List<HotelGuest> guestsToShow = new List<HotelGuest>();

            foreach (HotelGuest hotelGuest in HotelGuests)
            {
                if (hotelGuest.Id == id)
                {
                    guestsToShow.Add(hotelGuest);
                }
            }

            if (guestsToShow.Count == 1)
            {
                ShowGuest(guestsToShow[0]);
                return true;
            }
            else if (guestsToShow.Count > 1)
            {
                Console.WriteLine("Internal Error: There are more guests under same Id");
                foreach (HotelGuest foundGuest in guestsToShow)
                {
                    ShowGuest(foundGuest);
                }
                return false;
            }
            else
            {
                Console.WriteLine("No guests found with Id " + id);
                return false;
            }
        }


        public void ShowGuest(HotelGuest guest)
        {
            DateEntry guestCheckInDate = new DateEntry();
            DateEntry guestCheckOutDate = new DateEntry();
            guestCheckInDate = guest.CheckInDate;
            guestCheckOutDate = guest.CheckOutDate;

            string guestPaid;
            if (guest.Paid)
            {
                guestPaid = "Yes";
            }
            else
            {
                guestPaid = "NO";
            }

            
            
            Console.WriteLine("Id:             " + guest.Id);
            Console.WriteLine("Name:           " + guest.Name);
            Console.WriteLine("Pesel           " + guest.Pesel);
            Console.WriteLine("Home address:   " + guest.HomeAddress);
            Console.WriteLine($"Check-in date:  {guestCheckInDate.Day}.{guestCheckInDate.Month}.{guestCheckInDate.Year}");
            Console.WriteLine($"Check-out date: {guestCheckOutDate.Day}.{guestCheckOutDate.Month}.{guestCheckOutDate.Year}");
            Console.WriteLine("Room number:    " + guest.HotelRoomNumber);
            Console.WriteLine("Paid:           " + guestPaid);
        }

        public void ShowRoom(HotelRomService roomService)
        {
            roomService.ListRooms2();

            int roomNumber;
            string roomNumberFromString;
            Console.Write("Enter room number: ");
            roomNumberFromString = Console.ReadLine();
            Int32.TryParse(roomNumberFromString, out roomNumber);

            List<HotelGuest> guestsToShow = new List<HotelGuest>();

            for (int i = 0; i < HotelGuests.Count; i++)
            {
                if ((HotelGuests[i].Active) && (HotelGuests[i].HotelRoomNumber == roomNumber))
                {
                    guestsToShow.Add(HotelGuests[i]);
                }
            }

            if (guestsToShow.Count > 0)
            {
                foreach (HotelGuest guest in guestsToShow)
                {
                    ShowGuest(guest);
                }
            }
            else
            {
                Console.WriteLine("No reservations for this room");
            }

        }

        

        public bool GuestsView(MenuActionService actionService, HotelRomService roomService)
        {
            bool returnToMainMenu = false;

            Console.WriteLine("Guests Menu:\n");
            Console.WriteLine("What do you want to do?\n");

            var guestsMenu = actionService.GetMenuActionsByMenuName("Guests");


            foreach (var entry in guestsMenu)
            {
                Console.WriteLine($"{entry.Id}. {entry.Name}");
            }

            var operation = Console.ReadKey();
            
            switch (operation.KeyChar)
            {
                case '1':
                    Console.WriteLine();
                    AddNewGuest(roomService);
                    break;
                case '2':
                    Console.WriteLine();
                    CheckOutGuest();
                    break;
                case '3':
                    Console.WriteLine();
                    ShowRoom(roomService);
                    break;
                case '4':
                    Console.WriteLine();
                    //Console.WriteLine("Guest search is currently unavailable, but will be rolled out in the coming months");
                    Console.WriteLine("Guest search is currently unavailable, but will be implemented in the coming months");
                    break;
                case '5':
                    Console.WriteLine();
                    ListAllGuests();
                    break;
                case '6':
                    Console.WriteLine();
                    MarkVisitPaid();
                    break;
                case '0':
                    returnToMainMenu = true;
                    break;
                default:
                    Console.WriteLine("Action you entered doesn't exist");
                    break;
            }
            Console.WriteLine();
            
            return returnToMainMenu;

        }
    }
}
