using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TermProject
{
    internal class Ticket
    {
        public int TicketID { get; set; }
        public string EventName { get; set; }
        public DateTime EventDate { get; set; }
        public string SeatNumber { get; set; }
        public string ArtistName { get; set; }
        public string ImageURL { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }


        public Ticket(string eventName, DateTime eventDate, string seatNumber, string artistName, string imageURL, decimal price, int quantity)
        {
            EventName = eventName;
            EventDate = eventDate;
            SeatNumber = seatNumber;
            ArtistName = artistName;
            ImageURL = imageURL;
            Price = price;
            Quantity = quantity;
        }
    }
}
