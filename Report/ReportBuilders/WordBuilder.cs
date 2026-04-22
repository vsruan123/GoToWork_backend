using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Report.ReportBuilders;

public class WordBuilder
{
    private readonly Document _document;
    private readonly Body _body;

    public WordBuilder()
    {
        _document = new Document();
        _body = _document.AppendChild(new Body());
    }

    public WordBuilder AddHeader(string text)
    {
        var paragraph = _body.AppendChild(new Paragraph());
        var run = paragraph.AppendChild(new Run());
        var runProperties = run.AppendChild(new RunProperties());
        runProperties.Append(new Bold());
        runProperties.Append(new FontSize() { Val = "52" });
        run.AppendChild(new Text(text));
        return this;
    }

    public WordBuilder AddParagraph(string text)
    {
        var paragraph = _body.AppendChild(new Paragraph());
        var run = paragraph.AppendChild(new Run());
        run.AppendChild(new Text(text));
        return this;
    }

    public WordBuilder AddTable(List<string> headers, List<List<string>> data)
    {
        if (headers == null || headers.Count == 0)
            throw new ArgumentNullException(nameof(headers));
        if (data == null)
            throw new ArgumentNullException(nameof(data));
        if (data.Any(x => x.Count != headers.Count))
            throw new InvalidOperationException("headers.Length != data.Length");

        var table = new Table();
        var tableProperties = new TableProperties(
            new TableBorders(
                new TopBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                new BottomBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                new LeftBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                new RightBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                new InsideHorizontalBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                new InsideVerticalBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 }
            )
        );
        table.AppendChild(tableProperties);

        var tr = new TableRow();
        tr.Append(
            headers.Select(x => new TableCell(
                        new Paragraph(new Run(new Text(x)))
                        )
            )
        );
        table.Append(tr);

        table.Append(
            data.Select(x => new TableRow(
                    x.Select(y => new TableCell(
                        new Paragraph(new Run(new Text(y)))
                    ))
                ))
        );
        _body.Append(table);

        return this;
    }

    public byte[] Build()
    {
        var memory = new MemoryStream();
        using (var wordDocument = WordprocessingDocument.Create(memory, WordprocessingDocumentType.Document))
        {
            var mainPart = wordDocument.AddMainDocumentPart();
            mainPart.Document = _document;
            mainPart.Document.Save();
        }
        return memory.ToArray();
    }
}
