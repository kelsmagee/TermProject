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
        public string EventName { get; set; }
        public string ArtistName { get; set; }
        public string Venue { get; set; }
        public DateTime EventDate { get; set; }
        public string ImageURL { get; set; }

        public Event(int eventID, string eventName, string artistName, string venue, DateTime eventDate, string imageURL)
        {
            EventID = eventID;
            EventName = eventName;
            ArtistName = artistName;
            Venue = venue;
            EventDate = eventDate;
            ImageURL = imageURL;
        }

    }
}
