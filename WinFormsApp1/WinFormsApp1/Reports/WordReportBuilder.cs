using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace WinFormsApp1.Reports
{
    public class WordReportBuilder
    {
        private readonly string _filePath;
        private readonly Document _document;
        private readonly Body _body;

        public WordReportBuilder(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentNullException(nameof(filePath));

            if (File.Exists(filePath))
                File.Delete(filePath);

            _filePath = filePath;
            _document = new Document();
            _body = _document.AppendChild(new Body());
        }

        public WordReportBuilder AddHeader(string header)
        {
            var paragraph = _body.AppendChild(new Paragraph());
            var run = paragraph.AppendChild(new Run());
            run.AppendChild(new RunProperties(new Bold())); 
            run.AppendChild(new Text(header));
            return this;
        }

        public WordReportBuilder AddParagraph(string text)
        {
            var paragraph = _body.AppendChild(new Paragraph());
            var run = paragraph.AppendChild(new Run());
            run.AppendChild(new Text(text));
            return this;
        }

        public WordReportBuilder AddTable(int[] columnWidths, List<string[]> data)
        {
            if (columnWidths == null || columnWidths.Length == 0)
                throw new ArgumentNullException(nameof(columnWidths));
            if (data == null || data.Count == 0)
                throw new ArgumentNullException(nameof(data));
            if (data.Any(x => x.Length != columnWidths.Length))
                throw new InvalidOperationException("Количество колонок не совпадает с данными");

            var table = new Table();

            table.AppendChild(new TableProperties(
                new TableBorders(
                    new TopBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                    new BottomBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                    new LeftBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                    new RightBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                    new InsideHorizontalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                    new InsideVerticalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 }
                )
            ));

            var headerRow = new TableRow();
            for (int j = 0; j < columnWidths.Length; j++)
            {
                headerRow.Append(new TableCell(
                    new TableCellProperties(new TableCellWidth { Width = columnWidths[j].ToString(), Type = TableWidthUnitValues.Dxa }),
                    new Paragraph(new Run(new RunProperties(new Bold()), new Text(data.First()[j])))
                ));
            }
            table.Append(headerRow);

            foreach (var rowData in data.Skip(1))
            {
                var row = new TableRow();
                for (int j = 0; j < columnWidths.Length; j++)
                {
                    row.Append(new TableCell(
                        new Paragraph(new Run(new Text(rowData[j])))
                    ));
                }
                table.Append(row);
            }

            _body.Append(table);
            return this;
        }

        public void Build()
        {
            using var wordDocument = WordprocessingDocument.Create(_filePath, WordprocessingDocumentType.Document);
            var mainPart = wordDocument.AddMainDocumentPart();
            mainPart.Document = _document;
        }
    }
}