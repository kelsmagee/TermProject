using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.DataVisualization.Charting;

namespace TermProject
{
    public class ChartData
    {
        private int eventId;
        private User currentUser;
        private DatabaseManager db;

        public ChartData(int eventId, User currentUser)
        {
            this.eventId = eventId;
            this.currentUser = currentUser;
            db = new DatabaseManager();
        }


        public void ChartCreation(User currentUser, int eventId)
        {
            frmMain main = new frmMain(currentUser);
            frmChart chart = new frmChart(currentUser);
            frmViewReviews view = new frmViewReviews(eventId, currentUser);
            
            List<Rating> reviews = db.GetRatingsByEvent(1);
            view.dgvReviews.DataSource = reviews;
            int articCount = view.dgvReviews.Rows.Count;
            chart.chFirstReviews.Series["Reviews"].Points.AddXY("Artic Monkeys", articCount);

            reviews = db.GetRatingsByEvent(2);
            view.dgvReviews.DataSource = reviews;
            int mtCount = view.dgvReviews.Rows.Count;
            chart.chFirstReviews.Series["Reviews"].Points.AddXY("Mt.Joy", mtCount);


            reviews = db.GetRatingsByEvent(3);
            view.dgvReviews.DataSource = reviews;
            int backseatCount = view.dgvReviews.Rows.Count;
            chart.chFirstReviews.Series["Reviews"].Points.AddXY("The Backseat Lovers", backseatCount);

            reviews = db.GetRatingsByEvent(4);
            view.dgvReviews.DataSource = reviews;
            int mariasCount = view.dgvReviews.Rows.Count;
            chart.chFirstReviews.Series["Reviews"].Points.AddXY("The Marias", mariasCount);


            reviews = db.GetRatingsByEvent(5);
            view.dgvReviews.DataSource = reviews;
            int clairoCount = view.dgvReviews.Rows.Count;
            chart.chFirstReviews.Series["Reviews"].Points.AddXY("Clairo", clairoCount);

            reviews = db.GetRatingsByEvent(6);
            view.dgvReviews.DataSource = reviews;
            int dominicCount = view.dgvReviews.Rows.Count;
            chart.chSecondReviews.Series["Reviews"].Points.AddXY("Dominic Fike", dominicCount);


            reviews = db.GetRatingsByEvent(7);
            view.dgvReviews.DataSource = reviews;
            int websterCount = view.dgvReviews.Rows.Count;
            chart.chSecondReviews.Series["Reviews"].Points.AddXY("Faye Webster", websterCount);

            reviews = db.GetRatingsByEvent(8);
            view.dgvReviews.DataSource = reviews;
            int pinegroveCount = view.dgvReviews.Rows.Count;
            chart.chSecondReviews.Series["Reviews"].Points.AddXY("Mt.Joy", pinegroveCount);


            reviews = db.GetRatingsByEvent(9);
            view.dgvReviews.DataSource = reviews;
            int bridgersCount = view.dgvReviews.Rows.Count;
            chart.chSecondReviews.Series["Reviews"].Points.AddXY("Phoebe Bridgers", bridgersCount);

            reviews = db.GetRatingsByEvent(10);
            view.dgvReviews.DataSource = reviews;
            int waterCount = view.dgvReviews.Rows.Count;
            chart.chSecondReviews.Series["Reviews"].Points.AddXY("Del Water Gap", waterCount);

            chart.ShowDialog();
        }
    }
}
