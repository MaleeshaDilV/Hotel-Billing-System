using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBillingSystem2
{
    internal class Customer
    {
        public int No { get; set; }
        public string Name { get; set; }

        public DateTime CheckInDate { get; set; }
        public string RoomType { get; set; }
        public double BarLoungeCharges { get; set; }
        public double RestaurantCharges { get; set; }
        public double WellnessCharges { get; set; }
        public double AirportPickupCharges { get; set; }

        public double NetPayment {  get; set; }
    }
}
