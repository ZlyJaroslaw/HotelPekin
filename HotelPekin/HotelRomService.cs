using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelPekin
{
    internal class HotelRomService
    {
        public List<HotelRoom> hotelRooms;
        public HotelRomService() 
        {
            hotelRooms = new List<HotelRoom>();
        }

        public List<HotelRoom> MakeRoomList()
        {
            List<HotelRoom> listOfRooms = new List<HotelRoom>();

            bool wC = false;
            int floor = 1;
            //number, amount, is a hotel room, has WC, floor
            AddNewRoom(2, 2, true, wC, floor);
            AddNewRoom(3, 1, true, wC, floor);
            AddNewRoom(4, 2, true, wC, floor);
            AddNewRoom(5, 2, true, wC, floor);
            AddNewRoom(6, 4, true, wC, floor);
            AddNewRoom(7, 4, true, wC, floor);
            AddNewRoom(8, 0, false, wC, floor);
            AddNewRoom(9, 0, false, wC, floor);
            AddNewRoom(10, 0, false, wC, floor);
            wC = true;
            AddNewRoom(11, 4, true, wC, floor);
            AddNewRoom(12, 4, true, wC, floor);
            AddNewRoom(13, 4, true, wC, floor);
            AddNewRoom(14, 4, true, wC, floor);
            AddNewRoom(15, 4, true, wC, floor);

            floor = 2;
            wC = false;
            AddNewRoom(16, 4, true, wC, floor);
            AddNewRoom(17, 4, true, wC, floor);
            AddNewRoom(18, 4, true, wC, floor);
            AddNewRoom(19, 4, true, wC, floor);
            AddNewRoom(20, 4, true, wC, floor);
            AddNewRoom(21, 4, true, wC, floor);
            AddNewRoom(22, 0, false, wC, floor);
            AddNewRoom(23, 0, false, wC, floor);
            AddNewRoom(24, 0, false, wC, floor);
            wC = true;
            AddNewRoom(25, 4, true, wC, floor);
            AddNewRoom(26, 4, true, wC, floor);
            AddNewRoom(27, 4, true, wC, floor);
            AddNewRoom(28, 4, true, wC, floor);
            AddNewRoom(29, 4, true, wC, floor);

            floor = 3;
            wC = false;
            AddNewRoom(30, 4, true, wC, floor);
            AddNewRoom(31, 4, true, wC, floor);
            AddNewRoom(32, 4, true, wC, floor);
            AddNewRoom(33, 4, true, wC, floor);
            AddNewRoom(34, 4, true, wC, floor);
            AddNewRoom(35, 4, true, wC, floor);
            AddNewRoom(36, 0, false, wC, floor);
            AddNewRoom(37, 0, false, wC, floor);
            AddNewRoom(38, 0, false, wC, floor);
            wC = true;
            AddNewRoom(39, 4, true, wC, floor);
            AddNewRoom(40, 4, true, wC, floor);
            AddNewRoom(41, 4, true, wC, floor);
            AddNewRoom(42, 4, true, wC, floor);
            AddNewRoom(43, 4, true, wC, floor);

            listOfRooms = hotelRooms;
            return listOfRooms;
        }

        internal string PublicRoomDescription(int roomNumber)
        {
            if ((roomNumber == 8) || (roomNumber == 22) || (roomNumber == 36))
            {
                return "washroom";
            }
            else if ((roomNumber == 9) || (roomNumber == 23) || (roomNumber == 37))
            {
                return "bathroom";
            }
            else if ((roomNumber == 10) || (roomNumber == 24) || (roomNumber == 38))
            {
                return "dinning room";
            }
            return "living room";

        }

        internal void AddNewRoom(int roomNumber, int amount, bool isRoom, bool wC, int floor)
        {
            HotelRoom room = new HotelRoom() { Number = roomNumber, Amount = amount, IsRoom = isRoom, Wc = wC, Floor = floor };
            hotelRooms.Add(room);
        }

        internal HotelRoom ExportRoom(int roomNumber, List<HotelRoom> hotelRoomsList)
        {
            foreach (var room in hotelRoomsList)
            {
                if (room.Number == roomNumber)
                {
                    return room;
                };
            }
            return null;
        }

        internal void ListRooms()
        {
            string heading = "Number Amount WC";
            int actualFloor = -1;
            
            Console.WriteLine(heading);
            foreach (var room in hotelRooms)
            {
                if (room.Floor != actualFloor)
                {
                    actualFloor = room.Floor;
                    Console.WriteLine("\nFloor " + actualFloor + ":");
                    Console.WriteLine(heading);
                }

                if (room.IsRoom)
                {
                    Console.Write($"{room.Number}     {room.Amount}      ");
                    if (room.Wc)
                    {
                        Console.WriteLine("WC");
                    }
                    else
                    {
                        Console.WriteLine("No");
                    }
                }
                
            }
        }

        internal void ListRooms2()
        {
            List<HotelRoom> floor1 = new List<HotelRoom>();
            List<HotelRoom> floor2 = new List<HotelRoom>();
            List<HotelRoom> floor3 = new List<HotelRoom>();

            HotelRoom roomEntry = new HotelRoom();

            int actualFloor = -1;
            bool floorWarning = false;

            foreach (var room in hotelRooms)
            {
                if (room.Floor != actualFloor)
                {
                    actualFloor = room.Floor;
                }

                if (room.IsRoom)
                {
                    if (room.Floor == 1) { floor1.Add(room); }
                    else if (room.Floor == 2) { floor2.Add(room); }
                    else if (room.Floor == 3) { floor3.Add(room); }
                    else { floorWarning = true; }
                }

            }
            string heading1 = "Floor";
            string heading1space = "                ";
            string entryNullSpace = "                      ";
            string heading = "Number Amount WC      ";
            for (int i = 1; i <= 3; i++) { Console.Write(heading1 + i + heading1space); }
            Console.WriteLine();
            for (int i = 0; i < 3; i++) { Console.Write(heading); }
            Console.WriteLine();

            int linesCount;
            if (floor1.Count > floor2.Count) { linesCount = floor1.Count; }
            else { linesCount = floor2.Count; }
            if (floor3.Count > linesCount) { linesCount = floor3.Count; }

            for (int i = 0; i < linesCount; i++)
            {
                for (int j = 1; j <= 3; j++)
                {
                    if (j == 1)
                    {
                        if (floor1.Count < i - 1)
                        {
                            roomEntry = null;
                        }
                        else
                        {
                            roomEntry = floor1[i];
                        }
                        
                    }
                    else if (j == 2)
                    {
                        if (floor2.Count < i - 1)
                        {
                            roomEntry = null;
                        }
                        else
                        {
                            roomEntry = floor2[i];
                        }
                    }
                    else if (j == 3)
                    {
                        if (floor3.Count < i - 1)
                        {
                            roomEntry = null;
                        }
                        else
                        {
                            roomEntry = floor3[i];
                        }
                    }
                    else
                    {
                        roomEntry = null;
                    }

                    if (roomEntry == null)
                    {
                        Console.Write(entryNullSpace);
                    }
                    else
                    {
                        if (roomEntry.Number < 10) { Console.Write(" "); }

                        Console.Write($"{roomEntry.Number}     {roomEntry.Amount}      ");
                        if (roomEntry.Wc)
                        {
                            Console.Write("WC");
                        }
                        else
                        {
                            Console.Write("No");
                        }
                        Console.Write("       ");
                    }
                }
                Console.WriteLine();
            }

        }
    }
}
