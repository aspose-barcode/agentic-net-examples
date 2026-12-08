// Title: Render DataBar Stacked Barcodes to Multi-Page PDF
// Description: Demonstrates generating DataBar Expanded Stacked barcodes with varying column counts and exporting each barcode to its own page in a PDF document.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to configure DataBar symbology, adjust column counts, and combine generated images with Aspose.Pdf to create multi‑page PDF files. Developers working with product labeling, inventory tracking, or retail applications often need to produce stacked DataBar barcodes and embed them in documents for printing or distribution.
// Prompt: Render DataBar stacked barcodes with custom column counts, export each to separate PDF pages.
// Tags: databar, stacked, barcode, pdf, aspose.barcode, aspose.pdf, image generation

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Pdf;

/// <summary>
/// Generates DataBar Expanded Stacked barcodes with different column counts
/// and saves each barcode on a separate page of a PDF document.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output folder, generates barcodes,
    /// builds a PDF with one barcode per page, and writes the result to disk.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary output folder for the generated PDF.
        string outputFolder = Path.Combine(Path.GetTempPath(), "DataBarPdfDemo");
        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        // Full path of the resulting PDF file.
        string pdfPath = Path.Combine(outputFolder, "DataBarStacked.pdf");

        // Define the column counts to use (evaluation mode limits to 4 pages).
        int[] columnCounts = new int[] { 4, 6, 8, 10 };
        int pageCount = Math.Min(columnCounts.Length, 4);

        // Store generated barcode images in memory streams.
        var barcodeStreams = new List<MemoryStream>();

        // Generate a barcode for each column count.
        for (int i = 0; i < pageCount; i++)
        {
            int columns = columnCounts[i];
            using (var generator = new BarcodeGenerator(EncodeTypes.DatabarExpandedStacked, "(01)12345678901231"))
            {
                // Set image resolution and the number of DataBar columns.
                generator.Parameters.Barcode.XDimension.Pixels = 2;
                generator.Parameters.Barcode.DataBar.Columns = columns;

                // Save the barcode as PNG into a memory stream.
                var ms = new MemoryStream();
                generator.Save(ms, BarCodeImageFormat.Png);
                ms.Position = 0;
                barcodeStreams.Add(ms);
            }
        }

        // Create a new PDF document and add each barcode image to its own page.
        using (var pdfDoc = new Document())
        {
            foreach (var stream in barcodeStreams)
            {
                // Add a new page to the PDF.
                var page = pdfDoc.Pages.Add();

                // Configure the image to be placed on the page.
                var pdfImage = new Image
                {
                    ImageStream = stream,
                    FixWidth = 300.0,
                    FixHeight = 150.0,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new MarginInfo { Top = 20 }
                };

                // Add the image to the page's paragraph collection.
                page.Paragraphs.Add(pdfImage);
            }

            // Save the assembled PDF to the specified path.
            pdfDoc.Save(pdfPath);
        }

        // Release all memory streams now that the PDF has been saved.
        foreach (var stream in barcodeStreams)
        {
            stream.Dispose();
        }

        Console.WriteLine($"PDF with DataBar stacked barcodes saved to: {pdfPath}");
    }
}