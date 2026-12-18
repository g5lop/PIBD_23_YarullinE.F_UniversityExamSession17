using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using PdfSharp.Fonts;   // ← НОВОЕ

namespace WinFormsApp1.Builders
{
    public class PdfBuilder
    {
        private readonly string _filePath;
        private readonly Document _document;

        // ← НОВОЕ: ставим резолвер системных шрифтов ДО первого рендера
        static PdfBuilder()
        {
            if (GlobalFontSettings.FontResolver == null)
                GlobalFontSettings.FontResolver = new WindowsFontResolver();
        }

        public PdfBuilder(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentNullException(nameof(filePath));
            if (File.Exists(filePath))
                File.Delete(filePath);

            _filePath = filePath;
            _document = new Document();
            DefineStyles();
        }

        public PdfBuilder AddHeader(string header)
        {
            var paragraph = _document.AddSection().AddParagraph();
            paragraph.Style = "Header";
            paragraph.AddFormattedText(header);
            return this;
        }

        public PdfBuilder AddPieChart(string title, List<(string Caption, double Value)> data)
        {
            if (data == null || data.Count == 0)
                return this;

            var chart = new Chart(ChartType.Pie2D);
            var series = chart.SeriesCollection.AddSeries();
            series.Add(data.Select(x => x.Value).ToArray());

            var xseries = chart.XValues.AddXSeries();
            xseries.Add(data.Select(x => x.Caption).ToArray());

            chart.DataLabel.Type = DataLabelType.Percent;
            chart.DataLabel.Position = DataLabelPosition.OutsideEnd;
            chart.DataLabel.Font.Name = "Arial";

            chart.Width = Unit.FromCentimeter(16);
            chart.Height = Unit.FromCentimeter(11);

            var titleParagraph = chart.TopArea.AddParagraph();
            titleParagraph.Style = "Header";
            titleParagraph.AddFormattedText(title);

            _document.LastSection.Add(chart);
            return this;
        }

        public void Build()
        {
            var renderer = new PdfDocumentRenderer(true) { Document = _document };
            renderer.RenderDocument();
            renderer.PdfDocument.Save(_filePath);
        }

        private void DefineStyles()
        {
            var normal = _document.Styles["Normal"];
            normal.Font.Name = "Arial";
            normal.Font.Size = 11;

            var header = _document.Styles.AddStyle("Header", "Normal");
            header.Font.Bold = true;
            header.Font.Size = 16;
        }
    }
}