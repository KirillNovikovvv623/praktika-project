using System.Globalization;
using System.IO.Compression;
using System.Security;
using System.Text;
using KvalitetStroy.Core;

namespace KvalitetStroy.Exchange;

public class CsvExchangeService
{
    private readonly EstimateCalculator _calculator = new();

    public List<EstimateItem> ImportFromCsv(string csvContent)
    {
        var result = new List<EstimateItem>();
        var lines = csvContent.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        if (lines.Length < 2)
            throw new FormatException("Файл не содержит строк данных для импорта.");

        for (int i = 1; i < lines.Length; i++)
        {
            if (lines[i].Contains("ИТОГО", StringComparison.OrdinalIgnoreCase))
                continue;

            var cols = lines[i].Split(';');
            if (cols.Length < 6)
                throw new FormatException($"Ошибка формата в строке {i + 1}: ожидалось минимум 6 колонок, получено {cols.Length}.");

            decimal volume = decimal.Parse(cols[3].Trim().Replace(',', '.'), CultureInfo.InvariantCulture);
            decimal basePrice = decimal.Parse(cols[4].Trim().Replace(',', '.'), CultureInfo.InvariantCulture);
            decimal coeff = decimal.Parse(cols[5].Trim().Replace(',', '.'), CultureInfo.InvariantCulture);

            result.Add(new EstimateItem
            {
                WorkCode = cols[0].Trim(),
                WorkName = cols[1].Trim(),
                Unit = cols[2].Trim(),
                Volume = volume,
                BasePrice = basePrice,
                Coefficient = coeff,
                TotalCost = _calculator.CalculateItemCost(volume, basePrice, coeff)
            });
        }

        return result;
    }

    public string ExportStatementToCsv(ConstructionStatement statement)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Шифр работ;Наименование работ;Ед. изм.;Объем;Базовая цена;Коэффициент;Итоговая стоимость");

        foreach (var item in statement.Items)
        {
            sb.AppendLine(string.Join(";",
                item.WorkCode,
                item.WorkName,
                item.Unit,
                item.Volume.ToString("F3", CultureInfo.InvariantCulture),
                item.BasePrice.ToString("F2", CultureInfo.InvariantCulture),
                item.Coefficient.ToString("F4", CultureInfo.InvariantCulture),
                item.TotalCost.ToString("F2", CultureInfo.InvariantCulture)));
        }

        sb.AppendLine($";;;;;ИТОГО:;{statement.GrandTotal.ToString("F2", CultureInfo.InvariantCulture)}");
        return sb.ToString();
    }

    public void ExportStatementToXlsx(ConstructionStatement statement, string filePath)
    {
        if (File.Exists(filePath))
            File.Delete(filePath);

        using var archive = ZipFile.Open(filePath, ZipArchiveMode.Create);

        WriteEntry(archive, "[Content_Types].xml",
            "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
            "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
            "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
            "<Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
            "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>" +
            "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>" +
            "</Types>");

        WriteEntry(archive, "_rels/.rels",
            "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
            "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
            "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>" +
            "</Relationships>");

        WriteEntry(archive, "xl/workbook.xml",
            "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
            "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">" +
            "<sheets><sheet name=\"Ведомость\" sheetId=\"1\" r:id=\"rId1\"/></sheets>" +
            "</workbook>");

        WriteEntry(archive, "xl/_rels/workbook.xml.rels",
            "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
            "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
            "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/>" +
            "</Relationships>");

        var rows = new StringBuilder();
        rows.Append(BuildTextRow(1, new[] { $"ООО «Квалитет-Строй» — Сводная ведомость по объекту [{statement.ObjectCipher}] {statement.ObjectName}" }));
        rows.Append(BuildTextRow(2, new[] { "Шифр работ", "Наименование работ", "Ед. изм.", "Объем", "Базовая цена", "Коэффициент", "Итоговая стоимость, руб." }));

        int r = 3;
        foreach (var item in statement.Items)
        {
            rows.Append($"<row r=\"{r}\">");
            rows.Append(InlineStrCell($"A{r}", item.WorkCode));
            rows.Append(InlineStrCell($"B{r}", item.WorkName));
            rows.Append(InlineStrCell($"C{r}", item.Unit));
            rows.Append(NumCell($"D{r}", item.Volume));
            rows.Append(NumCell($"E{r}", item.BasePrice));
            rows.Append(NumCell($"F{r}", item.Coefficient));
            rows.Append(NumCell($"G{r}", item.TotalCost));
            rows.Append("</row>");
            r++;
        }

        rows.Append($"<row r=\"{r}\">");
        rows.Append(InlineStrCell($"F{r}", "ИТОГО:"));
        rows.Append(NumCell($"G{r}", statement.GrandTotal));
        rows.Append("</row>");

        WriteEntry(archive, "xl/worksheets/sheet1.xml",
            "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
            "<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">" +
            $"<sheetData>{rows}</sheetData>" +
            "</worksheet>");
    }

    private static void WriteEntry(ZipArchive archive, string entryName, string content)
    {
        var entry = archive.CreateEntry(entryName);
        using var writer = new StreamWriter(entry.Open(), new UTF8Encoding(false));
        writer.Write(content);
    }

    private static string BuildTextRow(int rowIndex, string[] values)
    {
        var sb = new StringBuilder($"<row r=\"{rowIndex}\">");
        for (int i = 0; i < values.Length; i++)
        {
            char col = (char)('A' + i);
            sb.Append(InlineStrCell($"{col}{rowIndex}", values[i]));
        }
        sb.Append("</row>");
        return sb.ToString();
    }

    private static string InlineStrCell(string cellRef, string text) =>
        $"<c r=\"{cellRef}\" t=\"inlineStr\"><is><t>{SecurityElement.Escape(text)}</t></is></c>";

    private static string NumCell(string cellRef, decimal val) =>
        $"<c r=\"{cellRef}\"><v>{val.ToString(CultureInfo.InvariantCulture)}</v></c>";
}
