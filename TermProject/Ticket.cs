using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TermProject
{
    public class Ticket
    {
        public int TicketID { get; set; }

        public int UserID { get; set; }
        public int EventID { get; set; }
        //public string Seat {  get; set; }     
        public int Quantity { get; set; }
        public DateTime PurchaseDate { get; set; }

        public Ticket()
        {

        }
      //  public Ticket(string eventName, DateTime eventDate, string artistName, string imageURL, decimal price, int quantity)
      //  {
      //      EventName = eventName;
      //      EventDate = eventDate;
      //      ArtistName = artistName;
      //      ImageURL = imageURL;
      //      Price = price;
      //      Quantity = quantity;
       // }
       public Ticket(int userId, int eventId, int quantity)
        {
            UserID = userId;
            EventID = eventId;
            Quantity = quantity;
            PurchaseDate = DateTime.Now;
        }

        public Ticket(int ticketId, int userId, int eventId, int quantity, DateTime purchaseDate)
        {
            TicketID = ticketId;
            UserID = userId;
            EventID = eventId;
            Quantity = quantity;
            PurchaseDate = purchaseDate;
        }
    }
}
