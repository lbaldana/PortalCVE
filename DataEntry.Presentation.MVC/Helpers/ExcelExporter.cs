using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using OfficeOpenXml;
using OfficeOpenXml.Drawing;
using OfficeOpenXml.Style;

public static class ExcelExporter
{
    // Layout:
    // L1: [preto] logo à esquerda + TÍTULO CENTRALIZADO (A1:N1 mesclado)
    // L2: [preto] linha vazia (sem merge)
    // L3: [preto] linha vazia (sem merge)  << nova linha vazia acima do site
    // L4: [preto] texto do site (A4:N4 mesclado)
    // L5: linha em branco (sem preto)
    // L6+: conteúdo

    public static byte[] ExportListsToExcel(
        IDictionary<string, IEnumerable<object>> sheetsData,
        byte[] logoBytes,
        string titulo,
        string siteName,
        string fonte = "Segoe UI"
    )
    {
        if (sheetsData == null || sheetsData.Count == 0)
            throw new ArgumentException("Nenhuma lista foi informada.", nameof(sheetsData));

        using (var package = new ExcelPackage())
        {
            foreach (var kv in sheetsData)
            {
                string sheetName = string.IsNullOrWhiteSpace(kv.Key) ? "Planilha" : kv.Key.Trim();
                var data = kv.Value ?? Enumerable.Empty<object>();

                var ws = package.Workbook.Worksheets.Add(SanitizeWorksheetName(sheetName));

                ws.Cells.Style.Font.Name = fonte;
                ws.Cells.Style.Font.Size = 10;

                int headerStartCol = 1;
                int headerEndCol = 14; // A..N

                // Fundo preto linhas 1..4
                var black1 = ws.Cells[1, headerStartCol, 1, headerEndCol];
                var black2 = ws.Cells[2, headerStartCol, 2, headerEndCol];
                var black3 = ws.Cells[3, headerStartCol, 3, headerEndCol];
                var black4 = ws.Cells[4, headerStartCol, 4, headerEndCol];

                foreach (var rng in new[] { black1, black2, black3, black4 })
                {
                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    rng.Style.Fill.BackgroundColor.SetColor(Color.Black);
                }

                // Alturas
                ws.Row(1).Height = 18; // título + logo
                ws.Row(2).Height = 10; // vazia
                ws.Row(3).Height = 10; // vazia (nova)
                ws.Row(4).Height = 14; // site

                // Logo 50% (175x35)
                if (logoBytes != null && logoBytes.Length > 0)
                {
                    using (var ms = new MemoryStream(logoBytes))
                    using (var img = Image.FromStream(ms))
                    {
                        var picture = ws.Drawings.AddPicture("Logo_" + Guid.NewGuid().ToString("N"), img);
                        picture.SetSize(175, 35);
                        picture.SetPosition(0, 4, 0, 8); // linha 1/coluna A com offset
                    }
                }

                // Título centralizado (A1:N1)
                var titleRange = ws.Cells[1, headerStartCol, 1, headerEndCol];
                titleRange.Merge = true;
                titleRange.Value = titulo ?? "";
                titleRange.Style.Font.Bold = true;
                titleRange.Style.Font.Size = 16;
                titleRange.Style.Font.Color.SetColor(Color.White);
                titleRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                titleRange.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                // Linha 2 e 3: vazias (sem merge)

                // Site (A4:N4)
                var siteRange = ws.Cells[4, headerStartCol, 4, headerEndCol];
                siteRange.Merge = true;
                siteRange.Value = BuildFooterLabel(siteName, sheetName);
                siteRange.Style.Font.Bold = true;
                siteRange.Style.Font.Size = 12;
                siteRange.Style.Font.Color.SetColor(Color.White);
                siteRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                siteRange.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                // Linha 5: vazia (sem fundo preto)
                int currentRow = 6; // conteúdo começa na linha 6

                var firstItem = data.Cast<object>().FirstOrDefault();
                if (firstItem == null)
                {
                    ws.Cells[currentRow, 1].Value = "Sem dados para exibir.";
                    ws.Cells[currentRow, 1].Style.Font.Italic = true;
                    ws.Cells[currentRow, 1].Style.Font.Color.SetColor(Color.DarkGray);
                    continue;
                }

                var props = GetExportableProperties(firstItem.GetType());
                int colCount = props.Length;

                // Cabeçalho (linha 6)
                for (int c = 0; c < colCount; c++)
                {
                    ws.Cells[currentRow, c + 1].Value = props[c].Name;
                }

                using (var headerRange = ws.Cells[currentRow, 1, currentRow, colCount])
                {
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    headerRange.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#F2F2F2"));
                    headerRange.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                }

                int dataStartRow = currentRow + 1;
                int r = dataStartRow;

                foreach (var item in data)
                {
                    for (int c = 0; c < colCount; c++)
                    {
                        var prop = props[c];
                        object value = prop.GetValue(item, null);

                        if (value is DateTime)
                        {
                            var dt = (DateTime)value;
                            ws.Cells[r, c + 1].Value = dt;
                            ws.Cells[r, c + 1].Style.Numberformat.Format = "dd/MM/yyyy HH:mm";
                        }
                        else
                        {
                            var ndt = value as DateTime?;
                            if (ndt.HasValue)
                            {
                                ws.Cells[r, c + 1].Value = ndt.Value;
                                ws.Cells[r, c + 1].Style.Numberformat.Format = "dd/MM/yyyy HH:mm";
                            }
                            else if (value is decimal || value is double || value is float)
                            {
                                ws.Cells[r, c + 1].Value = value;
                                ws.Cells[r, c + 1].Style.Numberformat.Format = "#,##0.00";
                            }
                            else
                            {
                                ws.Cells[r, c + 1].Value = value;
                            }
                        }
                    }
                    r++;
                }

                ws.Cells[currentRow, 1, r - 1, colCount].AutoFitColumns();

                using (var dataRange = ws.Cells[currentRow, 1, r - 1, colCount])
                {
                    dataRange.Style.Border.Top.Style = ExcelBorderStyle.Hair;
                    dataRange.Style.Border.Left.Style = ExcelBorderStyle.Hair;
                    dataRange.Style.Border.Right.Style = ExcelBorderStyle.Hair;
                    dataRange.Style.Border.Bottom.Style = ExcelBorderStyle.Hair;
                }

                ws.View.FreezePanes(dataStartRow, 1);

                for (int c = 1; c <= colCount; c++)
                {
                    if (ws.Column(c).Width < 12) ws.Column(c).Width = 12;
                }
            }

            return package.GetAsByteArray();
        }
    }

    public static byte[] ExportListToExcel<T>(
        string sheetName,
        IEnumerable<T> data,
        byte[] logoBytes,
        string titulo,
        string siteName,
        string fonte = "Segoe UI"
    )
    {
        var dict = new Dictionary<string, IEnumerable<object>>
        {
            { sheetName, data?.Cast<object>() ?? Enumerable.Empty<object>() }
        };
        return ExportListsToExcel(dict, logoBytes, titulo, siteName, fonte);
    }

    private static PropertyInfo[] GetExportableProperties(Type t)
    {
        return t
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead && p.GetIndexParameters().Length == 0)
            .ToArray();
    }

    private static string SanitizeWorksheetName(string name)
    {
        string invalid = new string(Path.GetInvalidFileNameChars()) + @":\/?*[]";
        foreach (var ch in invalid) name = name.Replace(ch.ToString(), "");
        if (string.IsNullOrWhiteSpace(name)) name = "Planilha";
        return name.Length > 31 ? name.Substring(0, 31) : name;
    }

    private static string BuildFooterLabel(string siteName, string sheetName)
    {
        siteName = string.IsNullOrWhiteSpace(siteName) ? "" : siteName.Trim();
        sheetName = string.IsNullOrWhiteSpace(sheetName) ? "" : sheetName.Trim();
        if (string.IsNullOrEmpty(siteName) && string.IsNullOrEmpty(sheetName))
            return "";
        if (string.IsNullOrEmpty(siteName))
            return sheetName;
        if (string.IsNullOrEmpty(sheetName))
            return siteName;
        return siteName + " - " + sheetName;
    }
}