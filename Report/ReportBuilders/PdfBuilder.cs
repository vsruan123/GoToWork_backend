using MigraDoc;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using PdfSharp.Fonts;

namespace Furniture.Reports.PDF;

public class PdfBuilder
{
    private readonly Document _document;

    public PdfBuilder()
    {
        GlobalFontSettings.UseWindowsFontsUnderWindows = true;
        _document = new Document();
        DefineStyles();
    }

    public PdfBuilder AddHeader(string header)
    {
        _document.AddSection().AddParagraph(header, MyStyles.BOLD);
        return this;
    }

    public PdfBuilder AddParagraph(string text)
    {
        _document.AddSection().AddParagraph(text, StyleNames.Normal);
        return this;
    }

    public PdfBuilder AddTable(List<string> headers, List<List<string>> data)
    {
        var table = _document.AddSection().AddTable();
        table.Borders.Visible = true;
        for (int i = 0; i < headers.Count; i++)
        {
            table.AddColumn(Unit.FromCentimeter(2));
        }
        var row = table.AddRow();
        for (int i = 0; i < headers.Count; i++)
        {
            row.Cells[i].AddParagraph(headers[i]);
        }
        for (int i = 0; i < data.Count; i++)
        {
            row = table.AddRow();
            for (int j = 0; j < headers.Count; j++)
            {
                row.Cells[j].AddParagraph(data[i][j]);
            }
        }

        return this;
    }

    public byte[] Build()
    {
        var renderer = new PdfDocumentRenderer()
        {
            Document = _document
        };
        renderer.RenderDocument();
        using var stream = new MemoryStream();
        renderer.PdfDocument.Save(stream, false);

        return stream.ToArray();
    }

    internal class MyStyles {
        public static string BOLD => "bold";
    }


    private void DefineStyles()
    {
        var style = _document.Styles.AddStyle(MyStyles.BOLD, StyleNames.Normal);
        style.Font.Size = Unit.FromPoint(26);
        style.Font.Bold = true;
    }
}
