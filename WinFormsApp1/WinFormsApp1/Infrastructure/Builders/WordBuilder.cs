using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace WinFormsApp1.Builders
{
    public class WordBuilder
    {
        private readonly string _filePath;
        private readonly List<string> _content;

        public WordBuilder(string filePath)
        {
            _filePath = filePath;
            _content = new List<string>();
        }

        public void AddTitle(string title)
        {
            _content.Add($"TITLE:{title}");
        }

        public void AddText(string text)
        {
            _content.Add($"TEXT:{text}");
        }

        public void AddTable(List<string> headers, List<List<string>> rows)
        {
            if (headers == null || headers.Count == 0)
                throw new ArgumentNullException(nameof(headers));
            if (rows == null)
                throw new ArgumentNullException(nameof(rows));

            string headerStr = string.Join("|", headers);
            _content.Add($"TABLE_START:{headerStr}");

            foreach (var row in rows)
            {
                _content.Add($"ROW:{string.Join("|", row)}");
            }

            _content.Add("TABLE_END");
        }

        public void Save()
        {
            using (WordprocessingDocument wordDocument = WordprocessingDocument.Create(
                _filePath, WordprocessingDocumentType.Document))
            {
                MainDocumentPart mainPart = wordDocument.AddMainDocumentPart();
                mainPart.Document = new Document();
                Body body = mainPart.Document.AppendChild(new Body());

                bool inTable = false;
                Table table = null;

                foreach (var line in _content)
                {
                    if (line.StartsWith("TITLE:"))
                    {
                        Paragraph para = body.AppendChild(new Paragraph());
                        Run run = para.AppendChild(new Run());
                        run.RunProperties = new RunProperties(new Bold(), new FontSize { Val = "32" });
                        run.AppendChild(new Text(line.Substring(6)));
                    }
                    else if (line.StartsWith("TEXT:"))
                    {
                        Paragraph para = body.AppendChild(new Paragraph());
                        Run run = para.AppendChild(new Run());
                        run.AppendChild(new Text(line.Substring(5)));
                    }
                    else if (line.StartsWith("TABLE_START:"))
                    {
                        inTable = true;
                        table = body.AppendChild(new Table());
                        table.AppendChild(new TableProperties(
                            new TableBorders(
                                new TopBorder { Val = BorderValues.Single, Size = 8 },
                                new BottomBorder { Val = BorderValues.Single, Size = 8 },
                                new LeftBorder { Val = BorderValues.Single, Size = 8 },
                                new RightBorder { Val = BorderValues.Single, Size = 8 },
                                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 8 },
                                new InsideVerticalBorder { Val = BorderValues.Single, Size = 8 }
                            )
                        ));

                        var headers = line.Substring(12).Split('|');
                        var headerRow = new TableRow();
                        foreach (var h in headers)
                        {
                            var run = new Run(new RunProperties(new Bold()), new Text(h));
                            var cell = new TableCell(new Paragraph(run));
                            headerRow.AppendChild(cell);
                        }
                        table.AppendChild(headerRow);
                    }
                    else if (line.StartsWith("ROW:") && inTable && table != null)
                    {
                        var cells = line.Substring(4).Split('|');
                        TableRow row = new TableRow();
                        foreach (var c in cells)
                        {
                            TableCell cell = new TableCell(new Paragraph(new Run(new Text(c))));
                            row.AppendChild(cell);
                        }
                        table.AppendChild(row);
                    }
                    else if (line == "TABLE_END")
                    {
                        inTable = false;
                        table = null;
                    }
                }
                mainPart.Document.Save();
            }
        }
    }

}