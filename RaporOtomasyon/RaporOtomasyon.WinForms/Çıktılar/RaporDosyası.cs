using System.Data;
using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using Excel = DocumentFormat.OpenXml.Spreadsheet;
using Word = DocumentFormat.OpenXml.Wordprocessing;

namespace RaporOtomasyon.Çıktılar;

internal static class RaporDosyası
{
    private static readonly CultureInfo Türkçe = CultureInfo.GetCultureInfo("tr-TR");
    private const string Vurgu = "1B4965";

    public static void Kaydet(DataTable veri, string başlık, string kaynak, string dosyaYolu)
    {
        if (veri.Columns.Count == 0)
        {
            throw new ArgumentException("Raporun sütunları boş olamaz.");
        }

        string hedef = Path.GetFullPath(dosyaYolu);
        string geçici = Path.Combine(Path.GetDirectoryName(hedef)!, "." + Guid.NewGuid().ToString("N") + ".tmp");
        try
        {
            switch (Path.GetExtension(hedef).ToLowerInvariant())
            {
                case ".pdf":
                    PdfYaz(veri, başlık, kaynak, geçici);
                    break;
                case ".xlsx":
                    ExcelYaz(veri, başlık, kaynak, geçici);
                    break;
                case ".docx":
                    WordYaz(veri, başlık, kaynak, geçici);
                    break;
                default:
                    throw new ArgumentException("PDF, Excel veya Word dosyası seçin.");
            }

            File.Move(geçici, hedef, true);
        }
        finally
        {
            File.Delete(geçici);
        }
    }

    private static void PdfYaz(DataTable veri, string başlık, string kaynak, string dosyaYolu)
    {
        MigraDoc.DocumentObjectModel.Color vurgu = MigraDoc.DocumentObjectModel.Color.FromRgb(27, 73, 101);
        MigraDoc.DocumentObjectModel.Color çizgi = MigraDoc.DocumentObjectModel.Color.FromRgb(215, 222, 229);

        Document belge = new Document();
        belge.Info.Title = başlık;
        belge.Styles["Normal"]!.Font.Name = "Arial";
        belge.Styles["Normal"]!.Font.Size = Unit.FromPoint(10);

        Section bölüm = belge.AddSection();
        bölüm.PageSetup.PageFormat = PageFormat.A4;
        bölüm.PageSetup.LeftMargin = Unit.FromPoint(42);
        bölüm.PageSetup.RightMargin = Unit.FromPoint(42);
        bölüm.PageSetup.TopMargin = Unit.FromPoint(44);
        bölüm.PageSetup.BottomMargin = Unit.FromPoint(58);

        Paragraph başlıkSatırı = bölüm.AddParagraph(başlık);
        başlıkSatırı.Format.Font.Size = Unit.FromPoint(22);
        başlıkSatırı.Format.Font.Bold = true;
        başlıkSatırı.Format.Font.Color = vurgu;
        başlıkSatırı.Format.SpaceAfter = Unit.FromPoint(6);
        Paragraph kaynakSatırı = bölüm.AddParagraph("Veri kaynağı: " + kaynak);
        kaynakSatırı.Format.SpaceAfter = Unit.FromPoint(14);

        Table tablo = bölüm.AddTable();
        tablo.Rows.LeftIndent = Unit.Zero;
        tablo.Borders.Width = Unit.FromPoint(0.5);
        tablo.Borders.Color = çizgi;
        tablo.LeftPadding = Unit.FromPoint(7);
        tablo.RightPadding = Unit.FromPoint(7);
        tablo.TopPadding = Unit.FromPoint(6);
        tablo.BottomPadding = Unit.FromPoint(6);

        for (int i = 0; i < veri.Columns.Count; i++)
        {
            tablo.AddColumn(Unit.FromPoint(510.5 / veri.Columns.Count));
        }

        Row üst = tablo.AddRow();
        üst.HeadingFormat = true;
        üst.Shading.Color = vurgu;
        üst.Format.Font.Color = Colors.White;
        üst.Format.Font.Bold = true;
        for (int i = 0; i < veri.Columns.Count; i++)
        {
            üst.Cells[i].AddParagraph(veri.Columns[i].ColumnName);
        }

        foreach (DataRow satır in veri.Rows)
        {
            Row hücreler = tablo.AddRow();
            for (int i = 0; i < veri.Columns.Count; i++)
            {
                Paragraph hücre = hücreler.Cells[i].AddParagraph(HücreMetni(satır[i]));
                if (satır[i] is int or decimal)
                {
                    hücre.Format.Alignment = ParagraphAlignment.Right;
                }
            }
        }

        Paragraph alt = bölüm.Footers.Primary.AddParagraph("Sayfa ");
        alt.Format.Font.Size = Unit.FromPoint(9);
        alt.Format.Alignment = ParagraphAlignment.Right;
        alt.AddPageField();

        PdfDocumentRenderer yazıcı = new PdfDocumentRenderer();
        yazıcı.Document = belge;
        yazıcı.RenderDocument();
        yazıcı.Save(dosyaYolu);
    }

    private static void ExcelYaz(DataTable veri, string başlık, string kaynak, string dosyaYolu)
    {
        using SpreadsheetDocument belge = SpreadsheetDocument.Create(dosyaYolu, SpreadsheetDocumentType.Workbook);
        WorkbookPart kitap = belge.AddWorkbookPart();
        WorksheetPart sayfa = kitap.AddNewPart<WorksheetPart>();
        WorkbookStylesPart biçimler = kitap.AddNewPart<WorkbookStylesPart>();
        biçimler.Stylesheet = ExcelBiçimleri();
        biçimler.Stylesheet.Save();

        Excel.Columns sütunlar = new Excel.Columns();
        for (int i = 0; i < veri.Columns.Count; i++)
        {
            int uzunluk = veri.Columns[i].ColumnName.Length;
            foreach (DataRow satır in veri.Rows)
            {
                uzunluk = Math.Max(uzunluk, HücreMetni(satır[i]).Length);
            }

            sütunlar.Append(new Excel.Column
            {
                Min = (uint)(i + 1), Max = (uint)(i + 1),
                Width = Math.Clamp(uzunluk + 4, 14, 44), CustomWidth = true
            });
        }

        Excel.SheetData satırlar = new Excel.SheetData();
        satırlar.Append(new Excel.Row(ExcelMetni(başlık, 4)) { Height = 24, CustomHeight = true });
        satırlar.Append(new Excel.Row(ExcelMetni("Veri kaynağı: " + kaynak)));
        Excel.Row üst = new Excel.Row();
        foreach (DataColumn sütun in veri.Columns)
        {
            üst.Append(ExcelMetni(sütun.ColumnName, 1));
        }
        satırlar.Append(üst);

        foreach (DataRow satır in veri.Rows)
        {
            Excel.Row excelSatırı = new Excel.Row();
            foreach (object? değer in satır.ItemArray)
            {
                excelSatırı.Append(ExcelHücresi(değer));
            }

            satırlar.Append(excelSatırı);
        }

        Excel.SheetViews görünümler = new Excel.SheetViews(new Excel.SheetView(
            new Excel.Pane { VerticalSplit = 3, TopLeftCell = "A4", ActivePane = Excel.PaneValues.BottomLeft, State = Excel.PaneStateValues.Frozen })
            { WorkbookViewId = 0 });
        sayfa.Worksheet = new Excel.Worksheet(görünümler, sütunlar, satırlar);
        sayfa.Worksheet.Save();

        kitap.Workbook = new Excel.Workbook(new Excel.BookViews(new Excel.WorkbookView()),
            new Excel.Sheets(new Excel.Sheet { Id = kitap.GetIdOfPart(sayfa), SheetId = 1, Name = "Rapor" }));
        kitap.Workbook.Save();
    }

    private static Excel.Stylesheet ExcelBiçimleri()
    {
        return new Excel.Stylesheet(
            new Excel.NumberingFormats(
                new Excel.NumberingFormat { NumberFormatId = 164, FormatCode = "dd.mm.yyyy" },
                new Excel.NumberingFormat { NumberFormatId = 165, FormatCode = "#,##0.00" }),
            new Excel.Fonts(
                new Excel.Font(new Excel.FontSize { Val = 11 }, new Excel.FontName { Val = "Calibri" }),
                new Excel.Font(new Excel.Bold(), new Excel.Color { Rgb = "FFFFFFFF" }),
                new Excel.Font(new Excel.Bold(), new Excel.FontSize { Val = 16 }, new Excel.Color { Rgb = "FF" + Vurgu })),
            new Excel.Fills(
                new Excel.Fill(new Excel.PatternFill { PatternType = Excel.PatternValues.None }),
                new Excel.Fill(new Excel.PatternFill { PatternType = Excel.PatternValues.Gray125 }),
                new Excel.Fill(new Excel.PatternFill(new Excel.ForegroundColor { Rgb = "FF" + Vurgu })
                    { PatternType = Excel.PatternValues.Solid })),
            new Excel.Borders(new Excel.Border()),
            new Excel.CellStyleFormats(new Excel.CellFormat()),
            new Excel.CellFormats(new Excel.CellFormat { FormatId = 0 },
                new Excel.CellFormat { FormatId = 0, FontId = 1, FillId = 2, ApplyFont = true, ApplyFill = true },
                new Excel.CellFormat { FormatId = 0, NumberFormatId = 164, ApplyNumberFormat = true },
                new Excel.CellFormat { FormatId = 0, NumberFormatId = 165, ApplyNumberFormat = true },
                new Excel.CellFormat { FormatId = 0, FontId = 2, ApplyFont = true }),
            new Excel.CellStyles(new Excel.CellStyle { Name = "Normal", FormatId = 0, BuiltinId = 0 }));
    }

    private static Excel.Cell ExcelHücresi(object? değer)
    {
        if (değer is DateTime tarih && tarih >= new DateTime(1900, 1, 1))
        {
            double seri = tarih.Date.ToOADate();
            if (tarih < new DateTime(1900, 3, 1))
            {
                seri--;
            }
            return ExcelSayısı(seri, 2);
        }

        if (değer is decimal tutar)
        {
            return ExcelSayısı(tutar, 3);
        }

        if (değer is int sayı)
        {
            return ExcelSayısı(sayı, 0);
        }

        return ExcelMetni(HücreMetni(değer));
    }

    private static Excel.Cell ExcelSayısı(IFormattable sayı, uint biçim)
    {
        return new Excel.Cell
        {
            DataType = Excel.CellValues.Number,
            StyleIndex = biçim,
            CellValue = new Excel.CellValue(sayı.ToString(null, CultureInfo.InvariantCulture))
        };
    }

    private static Excel.Cell ExcelMetni(string metin, uint biçim = 0)
    {
        return new Excel.Cell(new Excel.InlineString(new Excel.Text(metin) { Space = SpaceProcessingModeValues.Preserve }))
        {
            DataType = Excel.CellValues.InlineString,
            StyleIndex = biçim
        };
    }

    private static void WordYaz(DataTable veri, string başlık, string kaynak, string dosyaYolu)
    {
        using WordprocessingDocument belge = WordprocessingDocument.Create(dosyaYolu, WordprocessingDocumentType.Document);
        MainDocumentPart ana = belge.AddMainDocumentPart();
        Word.Body gövde = new Word.Body();
        gövde.Append(WordMetni(başlık, true, "42", Vurgu));
        gövde.Append(WordMetni("Veri kaynağı: " + kaynak, false, "20", "49545E"));

        Word.Table tablo = new Word.Table();
        tablo.Append(new Word.TableProperties(
            new Word.TableWidth { Type = Word.TableWidthUnitValues.Pct, Width = "5000" },
            new Word.TableBorders(
                new Word.TopBorder { Val = Word.BorderValues.Single, Color = "D7DEE5", Size = 4 },
                new Word.LeftBorder { Val = Word.BorderValues.Single, Color = "D7DEE5", Size = 4 },
                new Word.BottomBorder { Val = Word.BorderValues.Single, Color = "D7DEE5", Size = 4 },
                new Word.RightBorder { Val = Word.BorderValues.Single, Color = "D7DEE5", Size = 4 },
                new Word.InsideHorizontalBorder { Val = Word.BorderValues.Single, Color = "D7DEE5", Size = 4 },
                new Word.InsideVerticalBorder { Val = Word.BorderValues.Single, Color = "D7DEE5", Size = 4 }),
            new Word.TableLayout { Type = Word.TableLayoutValues.Fixed }));

        string genişlik = (10466 / veri.Columns.Count).ToString(CultureInfo.InvariantCulture);
        Word.TableGrid ızgara = new Word.TableGrid();
        Word.TableRow üst = new Word.TableRow(new Word.TableRowProperties(new Word.TableHeader()));
        foreach (DataColumn sütun in veri.Columns)
        {
            ızgara.Append(new Word.GridColumn { Width = genişlik });
            üst.Append(WordHücresi(sütun.ColumnName, genişlik, true));
        }
        tablo.Append(ızgara, üst);

        foreach (DataRow satır in veri.Rows)
        {
            Word.TableRow wordSatırı = new Word.TableRow(new Word.TableRowProperties(new Word.CantSplit()));
            foreach (object? değer in satır.ItemArray)
            {
                wordSatırı.Append(WordHücresi(HücreMetni(değer), genişlik, false));
            }
            tablo.Append(wordSatırı);
        }

        gövde.Append(tablo, new Word.SectionProperties(
            new Word.PageSize { Width = 11906, Height = 16838 },
            new Word.PageMargin { Top = 900, Bottom = 900, Left = 720, Right = 720, Header = 450, Footer = 450, Gutter = 0 }));
        ana.Document = new Word.Document(gövde);
        ana.Document.Save();
    }

    private static Word.TableCell WordHücresi(string metin, string genişlik, bool başlık)
    {
        Word.TableCellProperties ayarlar = new Word.TableCellProperties(
            new Word.TableCellWidth { Type = Word.TableWidthUnitValues.Dxa, Width = genişlik });
        if (başlık)
        {
            ayarlar.Append(new Word.Shading { Val = Word.ShadingPatternValues.Clear, Fill = Vurgu });
        }

        return new Word.TableCell(ayarlar, WordMetni(metin, başlık, "20", başlık ? "FFFFFF" : "182230"));
    }

    private static Word.Paragraph WordMetni(string metin, bool kalın, string boyut, string renk)
    {
        Word.RunProperties biçim = new Word.RunProperties(new Word.RunFonts { Ascii = "Arial", HighAnsi = "Arial" });
        if (kalın)
        {
            biçim.Append(new Word.Bold());
        }

        biçim.Append(new Word.Color { Val = renk }, new Word.FontSize { Val = boyut });
        return new Word.Paragraph(
            new Word.ParagraphProperties(new Word.SpacingBetweenLines { Before = "80", After = "80" }),
            new Word.Run(biçim, new Word.Text(metin) { Space = SpaceProcessingModeValues.Preserve }));
    }

    private static string HücreMetni(object? değer)
    {
        return değer switch
        {
            DateTime tarih => tarih.ToString("dd.MM.yyyy", Türkçe),
            decimal tutar => tutar.ToString("N2", Türkçe),
            _ => Convert.ToString(değer, Türkçe) ?? ""
        };
    }
}
