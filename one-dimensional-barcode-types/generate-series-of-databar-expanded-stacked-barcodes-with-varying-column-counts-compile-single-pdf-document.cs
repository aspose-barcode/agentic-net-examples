// Title: Generate DataBar Expanded Stacked barcodes and compile them into a PDF
// Description: This example creates several DataBar Expanded Stacked barcodes with varying column counts and merges the resulting images into a single PDF file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation (EncodeTypes.DatabarExpandedStacked) and Aspose.Pdf document creation. Useful for developers who need to produce multiple barcode images and combine them into reports, invoices, or shipping labels. The example highlights the BarcodeGenerator, barcode parameters, and PDF page handling classes.
// Prompt: Generate series of DataBar Expanded Stacked barcodes with varying column counts, compile single PDF document.
// Tags: databar, expandedstacked, barcode, pdf, aspose.barcode, aspose.pdf, image generation, c#

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Pdf;

/// <summary>
/// Program that generates DataBar Expanded Stacked barcodes with different column counts
/// and combines them into a single PDF document.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates barcode images, adds them to a PDF, and saves the result.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary output folder for the generated PDF
        string outputDir = Path.Combine(Path.GetTempPath(), "DataBarPdfDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define the column counts to use for each barcode (limited to 3 items for PDF evaluation mode)
        int[] columnCounts = new int[] { 4, 6, 8 };
        int maxItems = Math.Min(columnCounts.Length, 3);

        // Prepare a list that will hold the in‑memory barcode image streams
        List<MemoryStream> barcodeStreams = new List<MemoryStream>();

        // Generate a barcode image for each column count
        for (int i = 0; i < maxItems; i++)
        {
            int cols = columnCounts[i];

            // Initialize the barcode generator for DataBar Expanded Stacked symbology
            using (var generator = new BarcodeGenerator(EncodeTypes.DatabarExpandedStacked, "(01)12345678901231"))
            {
                // Set visual parameters: X‑dimension and number of columns
                generator.Parameters.Barcode.XDimension.Pixels = 2f;
                generator.Parameters.Barcode.DataBar.Columns = cols;
                // Optional: set rows if desired, e.g., generator.Parameters.Barcode.DataBar.Rows = 3;

                // Save the barcode as a PNG image into a memory stream
                var ms = new MemoryStream();
                generator.Save(ms, BarCodeImageFormat.Png);
                ms.Position = 0; // Reset stream position for later reading
                barcodeStreams.Add(ms);
            }
        }

        // Path for the final PDF document
        string pdfPath = Path.Combine(outputDir, "DataBarExpandedStacked.pdf");

        // Create a new PDF document and add each barcode image as a separate page
        using (var pdfDoc = new Document())
        {
            for (int i = 0; i < barcodeStreams.Count; i++)
            {
                // Add a new page to the PDF
                var page = pdfDoc.Pages.Add();

                // Configure the image object with sizing and alignment options
                var img = new Aspose.Pdf.Image
                {
                    ImageStream = barcodeStreams[i],
                    FixWidth = 200.0,
                    FixHeight = 100.0,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new MarginInfo { Top = 20, Bottom = 20 }
                };

                // Insert the image into the page's paragraph collection
                page.Paragraphs.Add(img);
            }

            // Save the assembled PDF to disk
            pdfDoc.Save(pdfPath);
        }

        // Release all memory streams now that the PDF has been saved
        foreach (var ms in barcodeStreams)
        {
            ms.Dispose();
        }

        // Inform the user where the PDF was created
        Console.WriteLine("PDF generated at: " + pdfPath);
    }
}