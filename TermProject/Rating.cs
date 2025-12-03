using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TermProject
{
    public class Rating
    {
        public int RatingID { get; set; }
        public int UserID { get; set; }
        public int EventID { get; set; }
        public int RatingAtmosphere {  get; set; }
        public int RatingSoundQuality { get; set; }
        public string WrittenReview {  get; set; }
        public DateTime RatingDate { get; set; }

        public Rating() 
        {

        }
        public Rating(int userID, int eventID, int ratingAtmosphere, int ratingSoundQuality, string writtenReview, DateTime ratingDate)
        {
            UserID = userID;
            EventID = eventID;
            RatingAtmosphere = ratingAtmosphere;
            RatingSoundQuality = ratingSoundQuality;
            WrittenReview = writtenReview;
            RatingDate = ratingDate;
        }

        public Rating(int ratingId, int userID, int eventID, int ratingAtmosphere, int ratingSoundQuality, string writtenReview, DateTime ratingDate) 
        {
            RatingID = ratingId;
            UserID = userID;
            EventID = eventID;
            RatingAtmosphere = ratingAtmosphere;
            RatingSoundQuality = ratingSoundQuality;
            WrittenReview = writtenReview;
            RatingDate = ratingDate;
        }
    }
}
