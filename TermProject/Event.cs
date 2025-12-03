using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TermProject
{
    public class Event
    {
        public int EventID { get; set; }
        public string ArtistName { get; set; }
        public string Venue { get; set; }
        public DateTime EventDate { get; set; }
        public int MaxCapacity { get; set; }
        public double TicketPrice { get; set; }
        public string ImagePath { get; set; }
        public string Description { get; set; }

        public Event() 
        {

        }
       
        public Event(int id, string artistName, string venue, DateTime eventDate, int maxCapacity, double ticketPrice, string imagePath, string description)
        {
            EventID = id;
            ArtistName = artistName;
            Venue = venue;
            EventDate = eventDate;
            MaxCapacity = maxCapacity;
            TicketPrice = ticketPrice;
            ImagePath = imagePath;
            Description = description;
        }

        public override string ToString()
        {
            return $"{ArtistName} @ {Venue} on {EventDate.ToShortDateString()}";
        }

    }
}
