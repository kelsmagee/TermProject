namespace TermProject
{
    partial class frmChart
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chFirstReviews = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chSecondReviews = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.chFirstReviews)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chSecondReviews)).BeginInit();
            this.SuspendLayout();
            // 
            // chFirstReviews
            // 
            chartArea1.Name = "ChartArea1";
            this.chFirstReviews.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chFirstReviews.Legends.Add(legend1);
            this.chFirstReviews.Location = new System.Drawing.Point(9, 10);
            this.chFirstReviews.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chFirstReviews.Name = "chFirstReviews";
            this.chFirstReviews.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Excel;
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Reviews";
            this.chFirstReviews.Series.Add(series1);
            this.chFirstReviews.Size = new System.Drawing.Size(482, 428);
            this.chFirstReviews.TabIndex = 0;
            this.chFirstReviews.Text = "chart1";
            // 
            // chSecondReviews
            // 
            chartArea2.Name = "ChartArea1";
            this.chSecondReviews.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chSecondReviews.Legends.Add(legend2);
            this.chSecondReviews.Location = new System.Drawing.Point(523, 10);
            this.chSecondReviews.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chSecondReviews.Name = "chSecondReviews";
            this.chSecondReviews.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Berry;
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Reviews";
            this.chSecondReviews.Series.Add(series2);
            this.chSecondReviews.Size = new System.Drawing.Size(446, 428);
            this.chSecondReviews.TabIndex = 1;
            this.chSecondReviews.Text = "chart1";
            // 
            // frmChart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(978, 477);
            this.Controls.Add(this.chSecondReviews);
            this.Controls.Add(this.chFirstReviews);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "frmChart";
            this.Text = "Chart";
            this.Load += new System.EventHandler(this.frmChart_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chFirstReviews)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chSecondReviews)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        internal System.Windows.Forms.DataVisualization.Charting.Chart chSecondReviews;
        internal System.Windows.Forms.DataVisualization.Charting.Chart chFirstReviews;
    }
}