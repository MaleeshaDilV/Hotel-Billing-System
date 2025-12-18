using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelBillingSystem2
{
    public partial class AddCustomerForm : Form
    {
        public AddCustomerForm()
        {
            InitializeComponent();
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form  = new Form1();
            form.Show();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            string name = txtname.Text;
            
            IRoom room = null;
            string roomtype = null;
            if (standard.Checked)
            {
                room = new StandardRoom();
                roomtype = "Standard";
            }
            else if (checkdouble.Checked)
            {
                room = new DoubleRoom();
                roomtype = "Double";
            }else if (deluxe.Checked)
            {
                room = new DeluxeRoom();
                roomtype = "Deluxe";
            }

            double barloungeCharges = double.Parse(txtbar.Text);
            double restaurantCharges = double.Parse(txtrest.Text);
            double wellnessCharges = double.Parse(txtwell.Text);
            double airportCharges = double.Parse(txtair.Text);
            double netPayment = room.getPrice();

            room = new BarLoungeDecorator(room, barloungeCharges);
            room = new RestaurantDecorator(room, restaurantCharges);
            room = new WellnessDecorator(room, wellnessCharges);
            room = new AirportPickupDecorator(room, airportCharges);

            Customer customer = new Customer();

            
            customer.Name = name;
            customer.RoomType = roomtype;
            customer.CheckInDate = DateTime.Now;
            customer.BarLoungeCharges = barloungeCharges;
            customer.RestaurantCharges= restaurantCharges;
            customer.WellnessCharges= wellnessCharges;
            customer.AirportPickupCharges = airportCharges;
            customer.NetPayment = netPayment;

            CustomerList.AddCustomers(customer);
            MessageBox.Show("Added Customer.");


        }
    }

    public interface IRoom
    {
        double getPrice();
    }
    public class StandardRoom : IRoom
    {
        public double getPrice()
        {
            return 15000;
        }
    }
    public class DoubleRoom : IRoom
    {
        public double getPrice()
        {
            return 22000;
        }
    }
    public class DeluxeRoom : IRoom
    {
        public double getPrice()
        {
            return 30000;
        }
    }
    public class RoomDecorator : IRoom {
        protected IRoom room;

        public RoomDecorator(IRoom room)
        {
            this.room = room;
        }
        public virtual double getPrice()
        {
            return room.getPrice();

        }
    }
    public class BarLoungeDecorator : RoomDecorator
    {
        private double price;
        public BarLoungeDecorator(IRoom room, double price) : base(room)
        {
            this.price = price;
        }
        public override double getPrice()
        {
            return room.getPrice() + price;
        }
    }

    public class RestaurantDecorator : RoomDecorator
    {
        private double price;
        public RestaurantDecorator(IRoom room,double price) : base(room)
        {
            this.price = price;

        }
        public override double getPrice()
        {
            return room.getPrice() + price;
        } 
    }

    public class WellnessDecorator : RoomDecorator
    {
        private double price;
        public WellnessDecorator(IRoom room,double price) : base(room)
        {
            this.price = price;
        }
        public override double getPrice()
        {
            return room.getPrice();
        }
    }
    public class AirportPickupDecorator : RoomDecorator
    {
        private double price;
        public AirportPickupDecorator(IRoom room,double price) : base(room)
        {
            this.price = price;
        }
        public override double getPrice()
        {
            return room.getPrice();
        }
    }

}
