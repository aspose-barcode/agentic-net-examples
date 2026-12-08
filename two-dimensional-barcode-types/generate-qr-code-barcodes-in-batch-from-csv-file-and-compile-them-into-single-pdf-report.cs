// Title: Batch QR Code Generation from CSV and PDF Report
// Description: Demonstrates reading text values from a CSV file, generating QR code barcodes for each entry, and compiling the images into a single PDF document.
// Category-Description: This example belongs to the Aspose.BarCode generation and Aspose.Pdf reporting category. It shows how to use BarcodeGenerator (EncodeTypes.QR) to create QR code images, collect them in memory, and embed them into a PDF using Aspose.Pdf Document. Developers often need to batch‑process data sources such as CSV files to produce barcode‑based reports or labels, and this pattern illustrates the typical workflow.
// Prompt: Generate QR Code barcodes in batch from CSV file and compile them into a single PDF report.
// Tags: qr code, batch generation, csv, pdf, aspose.barcode, aspose.pdf, barcode generation, report

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Pdf;

/// <summary>
/// Demonstrates batch generation of QR code barcodes from a CSV file and
/// compilation of the resulting images into a single PDF report using Aspose APIs.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Reads a CSV, creates QR codes, and builds a PDF.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // 1. Create a unique temporary working folder for all generated files.
        // --------------------------------------------------------------------
        string workFolder = Path.Combine(Path.GetTempPath(), "BarcodeBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // ---------------------------------------------------------------
        // 2. Prepare a sample CSV file (single column with text to encode).
        // ---------------------------------------------------------------
        string csvPath = Path.Combine(workFolder, "data.csv");
        string[] csvLines = new[]
        {
            "Text",
            "Hello",
            "World",
            "Aspose"
        };
        File.WriteAllLines(csvPath, csvLines, Encoding.UTF8);

        // ---------------------------------------------------------------
        // 3. Read the CSV file and collect the barcode texts (skip header).
        // ---------------------------------------------------------------
        var codeTexts = new System.Collections.Generic.List<string>();
        using (var sr = new StreamReader(csvPath))
        {
            bool firstLine = true;
            while (!sr.EndOfStream)
            {
                string line = sr.ReadLine();
                if (firstLine)
                {
                    firstLine = false;
                    continue; // skip header row
                }
                if (!string.IsNullOrWhiteSpace(line))
                {
                    codeTexts.Add(line.Trim());
                }
            }
        }

        // ---------------------------------------------------------------
        // 4. Limit the number of items to a maximum of 4 for PDF evaluation mode.
        // ---------------------------------------------------------------
        int maxItems = Math.Min(codeTexts.Count, 4);
        var barcodeStreams = new System.Collections.Generic.List<MemoryStream>();

        // ---------------------------------------------------------------
        // 5. Generate QR code images in memory for each text entry.
        // ---------------------------------------------------------------
        for (int i = 0; i < maxItems; i++)
        {
            string text = codeTexts[i];
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, text))
            {
                // Example QR code settings
                generator.Parameters.Barcode.XDimension.Pixels = 4f;
                generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

                var ms = new MemoryStream();
                generator.Save(ms, BarCodeImageFormat.Png);
                ms.Position = 0; // reset stream position for later reading
                barcodeStreams.Add(ms);
            }
        }

        // ---------------------------------------------------------------
        // 6. Create a PDF document and embed each QR code image on a separate page.
        // ---------------------------------------------------------------
        string pdfPath = Path.Combine(workFolder, "BarcodeReport.pdf");
        using (var pdfDoc = new Document())
        {
            for (int i = 0; i < barcodeStreams.Count; i++)
            {
                var page = pdfDoc.Pages.Add();
                var img = new Aspose.Pdf.Image
                {
                    ImageStream = barcodeStreams[i],
                    FixWidth = 200.0,
                    FixHeight = 200.0,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new MarginInfo { Top = 20 }
                };
                page.Paragraphs.Add(img);
            }
            pdfDoc.Save(pdfPath);
        }

        // ---------------------------------------------------------------
        // 7. Dispose of the memory streams now that the PDF has been saved.
        // ---------------------------------------------------------------
        foreach (var ms in barcodeStreams)
        {
            ms.Dispose();
        }

        // ---------------------------------------------------------------
        // 8. Output the location of the generated PDF report.
        // ---------------------------------------------------------------
        Console.WriteLine("PDF report generated at:");
        Console.WriteLine(pdfPath);
    }
}