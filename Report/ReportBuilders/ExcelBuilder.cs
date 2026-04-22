using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace Report.ReportBuilders;

public class ExcelBuilder
{
    private readonly SheetData _sheetData;
    private readonly MergeCells _mergeCells;
    private readonly Columns _columns;
    private uint _rowIndex = 0;

    public ExcelBuilder()
    {
        _sheetData = new SheetData();
        _mergeCells = new MergeCells();
        _columns = new Columns();
        _rowIndex = 1;
    }

    public ExcelBuilder AddHeader(string text, int startIndex, int count)
    {
        CreateCell(startIndex, _rowIndex, text, StyleIndex.BoldTextWithoutBorder);
        for (int i = startIndex + 1; i < startIndex + count; ++i)
        {
            CreateCell(i, _rowIndex, "",
            StyleIndex.BoldTextWithoutBorder);
        }
        _mergeCells.Append(new MergeCell()
        {
            Reference =
        new
        StringValue($"{GetExcelColumnName(startIndex)}{_rowIndex}:{GetExcelColumnName(startIndex + count - 1)}{_rowIndex}")
        });
        _rowIndex++;
        return this;
    }

    public ExcelBuilder AddParagraph(string text, int columnIndex)
    {
        CreateCell(columnIndex, _rowIndex++, text, StyleIndex.SimpleTextWithoutBorder);
        return this;
    }

    public ExcelBuilder AddTable(List<string> headers, List<List<string>> data)
    {
        if (headers == null || headers.Count == 0)
            throw new ArgumentNullException(nameof(headers));

        if (data == null)
            throw new ArgumentNullException(nameof(data));

        //if (data.Any(x => x.Count != data.Count))
        //    throw new InvalidOperationException("widths.Length != data.Length");

        uint counter = 1;
        _columns.Append(data.Select(x => new Column
        {
            Min = counter,
            Max = counter++,
            Width = 20,
            CustomWidth = true
        }
        ));

        for (var j = 0; j < headers.Count; ++j)
        {
            CreateCell(j, _rowIndex, headers[j], StyleIndex.BoldTextWithBorder);
        }
        _rowIndex++;

        for (var i = 0; i < data.Count; ++i)
        {
            for (var j = 0; j < data[i].Count; ++j)
            {
                CreateCell(j, _rowIndex, data[i][j], StyleIndex.SimpleTextWithBorder);
            }
            _rowIndex++;
        }
        return this;
    }

    public byte[] Build()
    {
        var memory = new MemoryStream();
        using var spreadsheetDocument = SpreadsheetDocument.Create(memory, SpreadsheetDocumentType.Workbook);
        var workbookpart = spreadsheetDocument.AddWorkbookPart();
        GenerateStyle(workbookpart);
        workbookpart.Workbook = new Workbook();
        var worksheetPart = workbookpart.AddNewPart<WorksheetPart>();
        worksheetPart.Worksheet = new Worksheet();
        if (_columns.HasChildren)
        {
            worksheetPart.Worksheet.Append(_columns);
        }
        worksheetPart.Worksheet.Append(_sheetData);
        var sheets = spreadsheetDocument.WorkbookPart!.Workbook.AppendChild(new Sheets());
        var sheet = new Sheet()
        {
            Id = spreadsheetDocument.WorkbookPart.GetIdOfPart(worksheetPart),
            SheetId = 1,
            Name = "Лист 1"
        };
        sheets.Append(sheet);
        if (_mergeCells.HasChildren)
        {
            worksheetPart.Worksheet.InsertAfter(_mergeCells, worksheetPart.Worksheet.Elements<SheetData>().First());
        }
        spreadsheetDocument.Save();
        return memory.ToArray();
    }

    private static void GenerateStyle(WorkbookPart workbookPart)
    {
        var workbookStylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
        workbookStylesPart.Stylesheet = new Stylesheet();


        var fonts = new Fonts()
        {
            Count = 2,
            KnownFonts = BooleanValue.FromBoolean(true)
        };
        fonts.Append(new Font
        {
            FontSize = new FontSize() { Val = 11 },
            FontName = new FontName() { Val = "Calibri" },
            FontFamilyNumbering = new FontFamilyNumbering() { Val = 2 },
            FontScheme = new FontScheme()
            {
                Val = new EnumValue<FontSchemeValues>(FontSchemeValues.Minor)
            }
        });
        fonts.Append(new Font
        {
            FontSize = new FontSize() { Val = 11 },
            FontName = new FontName() { Val = "Calibri" },
            Bold = new Bold(),
            FontFamilyNumbering = new FontFamilyNumbering() { Val = 2 },
            FontScheme = new FontScheme()
            {
                Val = new EnumValue<FontSchemeValues>(FontSchemeValues.Minor)
            }
        });
        workbookStylesPart.Stylesheet.Append(fonts);



        var fills = new Fills() { Count = 1 };
        fills.Append(new Fill
        {
            PatternFill = new PatternFill()
            {
                PatternType = new EnumValue<PatternValues>(PatternValues.None)
            }
        });
        workbookStylesPart.Stylesheet.Append(fills);



        var borders = new Borders() { Count = 2 };
        borders.Append(new Border
        {
            LeftBorder = new LeftBorder(),
            RightBorder = new RightBorder(),
            TopBorder = new TopBorder(),
            BottomBorder = new BottomBorder(),
            DiagonalBorder = new DiagonalBorder()
        });
        borders.Append(new Border
        {
            LeftBorder = new LeftBorder() { Style = BorderStyleValues.Thick },
            RightBorder = new RightBorder() { Style = BorderStyleValues.Thick },
            TopBorder = new TopBorder() { Style = BorderStyleValues.Thick },
            BottomBorder = new BottomBorder() { Style = BorderStyleValues.Thick },
            DiagonalBorder = new DiagonalBorder()
        });
        workbookStylesPart.Stylesheet.Append(borders);



        var cellFormats = new CellFormats() { Count = 4 };
        cellFormats.Append(new CellFormat
        {
            NumberFormatId = 0,
            FormatId = 0,
            FontId = 0,
            BorderId = 0,
            FillId = 0,
            Alignment = new Alignment()
            {
                Horizontal = HorizontalAlignmentValues.Left,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            }
        });
        cellFormats.Append(new CellFormat
        {
            NumberFormatId = 0,
            FormatId = 0,
            FontId = 1,
            BorderId = 0,
            FillId = 0,
            Alignment = new Alignment()
            {
                Horizontal = HorizontalAlignmentValues.Left,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            }
        });
        cellFormats.Append(new CellFormat
        {
            NumberFormatId = 0,
            FormatId = 0,
            FontId = 0,
            BorderId = 1,
            FillId = 0,
            Alignment = new Alignment()
            {
                Horizontal = HorizontalAlignmentValues.Left,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            }
        });
        cellFormats.Append(new CellFormat
        {
            NumberFormatId = 0,
            FormatId = 0,
            FontId = 1,
            BorderId = 1,
            FillId = 0,
            Alignment = new Alignment()
            {
                Horizontal = HorizontalAlignmentValues.Left,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            }
        });
        workbookStylesPart.Stylesheet.Append(cellFormats);
    }


    private enum StyleIndex
    {
        SimpleTextWithoutBorder = 0,
        BoldTextWithoutBorder = 1,
        SimpleTextWithBorder = 2,
        BoldTextWithBorder = 3,
    }

    private void CreateCell(int columnIndex, uint rowIndex, string text, StyleIndex styleIndex)
    {
        var row = _sheetData.Elements<Row>().FirstOrDefault(r => r.RowIndex! == rowIndex);
        if (row == null)
        {
            row = new Row() { RowIndex = rowIndex };
            _sheetData.Append(row);
        }

        var columnName = GetExcelColumnName(columnIndex);
        var cellReference = columnName + rowIndex;
        var newCell = row.Elements<Cell>()
            .FirstOrDefault(c => c.CellReference != null && c.CellReference.Value == cellReference);

        if (newCell == null)
        {
            Cell? refCell = null;
            foreach (Cell cell in row.Elements<Cell>())
            {
                if (cell.CellReference?.Value != null && cell.CellReference.Value.Length == cellReference.Length)
                {
                    if (string.Compare(cell.CellReference.Value, cellReference, true) > 0)
                    {
                        refCell = cell;
                        break;
                    }
                }
            }
            newCell = new Cell() { CellReference = cellReference };
            row.InsertBefore(newCell, refCell);
        }
        newCell.CellValue = new CellValue(text);
        newCell.DataType = CellValues.String;
        newCell.StyleIndex = (uint)styleIndex;
    }

    private static string GetExcelColumnName(int columnNumber)
    {
        columnNumber += 1;
        int dividend = columnNumber;
        string columnName = string.Empty;
        int modulo;
        while (dividend > 0)
        {
            modulo = (dividend - 1) % 26;
            columnName = Convert.ToChar(65 + modulo).ToString() + columnName;
            dividend = (dividend - modulo) / 26;
        }
        return columnName;
    }
}
