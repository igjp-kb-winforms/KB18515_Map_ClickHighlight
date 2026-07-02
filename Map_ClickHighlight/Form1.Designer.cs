namespace Map_ClickHighlight
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ultraGeographicMap1 = new Infragistics.Win.DataVisualization.UltraGeographicMap();
            ((System.ComponentModel.ISupportInitialize)ultraGeographicMap1).BeginInit();
            SuspendLayout();
            // 
            // ultraGeographicMap1
            // 
            ultraGeographicMap1.BackColor = Color.White;
            ultraGeographicMap1.CrosshairPoint = new Infragistics.Win.DataVisualization.Point(double.NaN, double.NaN);
            ultraGeographicMap1.Dock = DockStyle.Fill;
            ultraGeographicMap1.HorizontalViewScrollbarCornerRadius = double.NaN;
            ultraGeographicMap1.HorizontalViewScrollbarHeight = double.NaN;
            ultraGeographicMap1.HorizontalViewScrollbarInset = double.NaN;
            ultraGeographicMap1.HorizontalViewScrollbarMaxOpacity = double.NaN;
            ultraGeographicMap1.HorizontalViewScrollbarShouldAddAutoTrackInsets = true;
            ultraGeographicMap1.HorizontalViewScrollbarStrokeThickness = double.NaN;
            ultraGeographicMap1.HorizontalViewScrollbarTrackEndInset = double.NaN;
            ultraGeographicMap1.HorizontalViewScrollbarTrackStartInset = double.NaN;
            ultraGeographicMap1.Location = new Point(0, 0);
            ultraGeographicMap1.Name = "ultraGeographicMap1";
            ultraGeographicMap1.PreviewPathOpacity = double.NaN;
            ultraGeographicMap1.ResizeIdleMilliseconds = 250;
            ultraGeographicMap1.ScrollbarsAnimationDuration = 300;
            ultraGeographicMap1.Size = new Size(928, 564);
            ultraGeographicMap1.TabIndex = 0;
            ultraGeographicMap1.Text = "ultraGeographicMap1";
            ultraGeographicMap1.VerticalViewScrollbarCornerRadius = double.NaN;
            ultraGeographicMap1.VerticalViewScrollbarInset = double.NaN;
            ultraGeographicMap1.VerticalViewScrollbarMaxOpacity = double.NaN;
            ultraGeographicMap1.VerticalViewScrollbarShouldAddAutoTrackInsets = true;
            ultraGeographicMap1.VerticalViewScrollbarStrokeThickness = double.NaN;
            ultraGeographicMap1.VerticalViewScrollbarTrackEndInset = double.NaN;
            ultraGeographicMap1.VerticalViewScrollbarTrackStartInset = double.NaN;
            ultraGeographicMap1.VerticalViewScrollbarWidth = double.NaN;
            ultraGeographicMap1.WindowRectMinWidth = 5E-06D;
            ultraGeographicMap1.WorldRect = new Infragistics.Win.DataVisualization.Rectangle(-180D, -85.05112878D, 360D, 170.10225756D);
            ultraGeographicMap1.SeriesMouseLeftButtonDown += ultraGeographicMap1_SeriesMouseLeftButtonDown;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(928, 564);
            Controls.Add(ultraGeographicMap1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)ultraGeographicMap1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Infragistics.Win.DataVisualization.UltraGeographicMap ultraGeographicMap1;
    }
}
