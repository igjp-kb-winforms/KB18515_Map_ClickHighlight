using Infragistics.Win.DataVisualization;
using System.ComponentModel;

namespace Map_ClickHighlight
{
    public partial class Form1 : Form
    {
        private GeographicShapeSeries? shapeSeries1;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ultraGeographicMap1.Zoomable = true;

            this.shapeSeries1 = new GeographicShapeSeries();

            var shapeSeriesShapeFileConverter = new ShapefileConverter();
            shapeSeriesShapeFileConverter.ImportCompleted += ShapeSeriesShapeFileConverter_ImportCompleted;
            shapeSeriesShapeFileConverter.ShapefileSource = new Uri(Path.Combine(AppContext.BaseDirectory, @"shapeFiles\world_countries.shp"), UriKind.Absolute);
            shapeSeriesShapeFileConverter.DatabaseSource = new Uri(Path.Combine(AppContext.BaseDirectory, @"shapeFiles\world_countries.dbf"), UriKind.Absolute);

            this.ultraGeographicMap1.Series.Add(this.shapeSeries1);
        }

        private void ShapeSeriesShapeFileConverter_ImportCompleted(object? sender, AsyncCompletedEventArgs e)
        {
            if (e.Error != null || e.Cancelled)
                return;

            if (sender is not ShapefileConverter converter)
                return;

            if (this.shapeSeries1 == null)
                return;

            this.shapeSeries1.DataSource = converter;
            this.shapeSeries1.ShapeMemberPath = "Points";
            this.shapeSeries1.Brush = new SolidColorBrush(Color.CadetBlue);
            this.shapeSeries1.Outline = new SolidColorBrush(Color.Blue);
        }

        private void ultraGeographicMap1_SeriesMouseLeftButtonDown(object sender, ChartMouseButtonEventArgs e)
        {
            if (e.Item is ShapefileRecord record)
            {
                var data = new List<MyDataItem>
                {
                    new MyDataItem { Points = record.Points }
                };

                var seriesName = record.Fields.FirstOrDefault().Value?.ToString();

                if (string.IsNullOrEmpty(seriesName))
                    return;

                var series = new GeographicShapeSeries
                {
                    Name = seriesName,
                    DataSource = data,
                    ShapeMemberPath = nameof(MyDataItem.Points),
                    Brush = Brushes.Pink,
                    Outline = Brushes.Red
                };

                ultraGeographicMap1.Series.Add(series);
                return;
            }

            if (e.Item is MyDataItem)
            {
                var foundSeries = ultraGeographicMap1.Series
                    .FirstOrDefault(series => series.Name == e.Series.Name);

                if (foundSeries != null)
                {
                    ultraGeographicMap1.Series.Remove(foundSeries);
                }
            }
        }

        public class MyDataItem
        {
            public List<List<Infragistics.Win.DataVisualization.Point>> Points { get; set; }
        }
    }
}
