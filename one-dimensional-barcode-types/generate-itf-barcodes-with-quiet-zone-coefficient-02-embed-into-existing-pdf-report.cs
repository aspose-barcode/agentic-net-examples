// Title: Generate ITF14 barcode with custom quiet zone and embed into PDF
// Description: Demonstrates creating an ITF14 barcode with a specified quiet zone coefficient, then inserting the barcode image into an existing PDF report.
// Category-Description: This example belongs to the Aspose.BarCode PDF integration category, illustrating how to generate barcodes (using BarcodeGenerator, EncodeTypes) and embed them into PDF documents (using Aspose.Pdf Document, Image). Typical use cases include adding product identifiers or inventory tags to generated reports. Developers often need to control barcode dimensions, quiet zones, and placement within PDFs.
// Prompt: Generate ITF barcodes with quiet zone coefficient 0.2, embed into existing PDF report.
// Tags: itf14, barcode, quietzone, pdf, aspose.barcode, aspose.pdf, image-embedding, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Pdf;

/// <summary>
/// Demonstrates generating an ITF14 barcode with a custom quiet zone coefficient and embedding it into a PDF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, ensures the PDF exists, and inserts the barcode image.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // Define input data and desired quiet zone coefficient
        // ------------------------------------------------------------
        string pdfPath = "Report.pdf";
        string barcodeText = "12345678901231"; // 14 digits required for ITF14
        double requestedQuietZoneCoef = 0.2;   // Desired coefficient (invalid per API)

        // ------------------------------------------------------------
        // Validate quiet zone coefficient and fall back to default if needed
        // ------------------------------------------------------------
        int quietZoneCoef;
        if (requestedQuietZoneCoef < 1 || requestedQuietZoneCoef != Math.Floor(requestedQuietZoneCoef))
        {
            Console.WriteLine("Quiet zone coefficient must be an integer >= 10. Using default value 10.");
            quietZoneCoef = 10;
        }
        else
        {
            quietZoneCoef = (int)requestedQuietZoneCoef;
            if (quietZoneCoef < 10)
            {
                Console.WriteLine("Quiet zone coefficient must be >= 10. Using default value 10.");
                quietZoneCoef = 10;
            }
        }

        // ------------------------------------------------------------
        // Ensure the target PDF file exists; create a simple one if it does not
        // ------------------------------------------------------------
        if (!File.Exists(pdfPath))
        {
            using (var doc = new Document())
            {
                doc.Pages.Add();
                doc.Save(pdfPath);
            }
        }

        // ------------------------------------------------------------
        // Generate the ITF14 barcode and store it in a memory stream
        // ------------------------------------------------------------
        MemoryStream barcodeStream = new MemoryStream();
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, barcodeText))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Parameters.Barcode.ITF.QuietZoneCoef = quietZoneCoef;
            generator.Save(barcodeStream, BarCodeImageFormat.Png);
        }
        barcodeStream.Position = 0; // Reset stream position for reading

        // ------------------------------------------------------------
        // Embed the barcode image into the first page of the PDF
        // ------------------------------------------------------------
        using (var pdfDoc = new Document(pdfPath))
        {
            // Ensure there is at least one page to work with
            if (pdfDoc.Pages.Count == 0)
                pdfDoc.Pages.Add();

            var page = pdfDoc.Pages[1];
            var pdfImage = new Aspose.Pdf.Image
            {
                ImageStream = barcodeStream,
                FixWidth = 200.0,
                FixHeight = 100.0,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new MarginInfo { Top = 20 }
            };
            page.Paragraphs.Add(pdfImage);
            pdfDoc.Save(pdfPath);
        }

        // ------------------------------------------------------------
        // Clean up resources
        // ------------------------------------------------------------
        barcodeStream.Dispose();

        Console.WriteLine($"Barcode embedded into PDF: {pdfPath}");
    }
}