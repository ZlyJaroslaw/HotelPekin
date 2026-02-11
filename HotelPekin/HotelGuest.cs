using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelPekin
{
    internal class HotelGuest
    {
        internal int Id { get; set; }
        internal string Name { get; set; }
        internal string Pesel { get; set; }
        internal string HomeAddress { get; set; }
        internal int HotelRoomNumber { get; set; }
        internal DateEntry CheckInDate { get; set; }
        internal DateEntry CheckOutDate { get; set; }
        internal int CheckInDay { get; set; }
        internal int CheckInMonth { get; set; }
        internal int CheckInYear { get; set;}
        internal int CheckOutDay { get; set; }
        internal int CheckOutMonth { get; set;}
        internal int CheckOutYear { get; set; }
        internal bool Paid { get; set; }
        internal bool Active { get; set; }
        internal bool Cancelled { get; set; }
        internal bool WholeRoomReserved { get; set; }
    }
}
