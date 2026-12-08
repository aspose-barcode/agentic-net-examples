// Title: Generate PDF with a Grid of Barcodes
// Description: Creates a PDF document containing a 2x2 grid where each cell displays a barcode of a different symbology and checksum configuration.
// Category-Description: This example demonstrates how to use Aspose.BarCode to generate barcode images and embed them into a PDF using Aspose.Pdf. It covers barcode generation with various symbologies, enabling or disabling checksums, and arranging images in a grid layout. Developers working on document automation, reporting, or batch barcode creation will find these APIs useful for producing printable PDFs with mixed barcode types.
// Prompt: Generate a PDF document with a grid of barcodes, each cell using a different symbology and checksum setting.
// Tags: barcode, symbology, pdf, aspose.barcode, aspose.pdf, generation, grid

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Pdf;

/// <summary>
/// Demonstrates generating a PDF that contains a grid of barcodes,
/// each using a different symbology and checksum configuration.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates barcode images, arranges them in a 2x2 grid,
    /// and saves the result as a PDF file.
    /// </summary>
    static void Main()
    {
        // Define the output PDF file path.
        string outputPdf = Path.Combine(Directory.GetCurrentDirectory(), "BarcodesGrid.pdf");

        // List of barcode specifications: symbology, text, and checksum setting.
        var barcodes = new List<(BaseEncodeType Type, string Text, EnableChecksum Checksum)>
        {
            (EncodeTypes.Code39, "CODE39", EnableChecksum.No),          // optional checksum disabled
            (EncodeTypes.Codabar, "A12345B", EnableChecksum.Yes),      // optional checksum enabled
            (EncodeTypes.Code128, "CODE128", EnableChecksum.Yes),     // obligatory checksum (must be enabled)
            (EncodeTypes.QR, "https://example.com", EnableChecksum.No) // QR (checksum not applicable)
        };

        // Generate barcode images and store them in memory streams.
        var barcodeStreams = new List<MemoryStream>();

        foreach (var (type, text, checksum) in barcodes)
        {
            // Create a barcode generator for the current specification.
            var generator = new BarcodeGenerator(type, text);
            generator.Parameters.Barcode.IsChecksumEnabled = checksum;

            // If checksum is required, ensure it is displayed on the barcode.
            if (checksum == EnableChecksum.Yes)
            {
                generator.Parameters.Barcode.ChecksumAlwaysShow = true;
            }

            // Save the barcode as a PNG image into a memory stream.
            var ms = new MemoryStream();
            generator.Save(ms, BarCodeImageFormat.Png);
            ms.Position = 0; // Reset stream position for later reading.
            barcodeStreams.Add(ms);
        }

        // Create a new PDF document and add a single page.
        using (var pdfDoc = new Document())
        {
            var page = pdfDoc.Pages.Add();

            // Determine page dimensions and calculate cell size for a 2x2 grid.
            double pageWidth = page.PageInfo.Width;
            double pageHeight = page.PageInfo.Height;
            int cols = 2;
            int rows = 2;
            double cellWidth = pageWidth / cols;
            double cellHeight = pageHeight / rows;

            // Place each barcode image into its corresponding cell.
            for (int i = 0; i < barcodeStreams.Count; i++)
            {
                int row = i / cols;
                int col = i % cols;

                // Calculate rectangle coordinates for the current cell.
                double llx = col * cellWidth;                     // lower‑left X
                double urx = (col + 1) * cellWidth;               // upper‑right X
                double ury = pageHeight - row * cellHeight;      // upper‑right Y
                double lly = pageHeight - (row + 1) * cellHeight; // lower‑left Y

                var rect = new Aspose.Pdf.Rectangle(llx, lly, urx, ury);

                // Add the barcode image to the PDF page within the calculated rectangle.
                page.AddImage(barcodeStreams[i], rect, (int)cellWidth, (int)cellHeight, true);
            }

            // Save the assembled PDF to disk.
            pdfDoc.Save(outputPdf);
        }

        // Release all memory streams used for barcode images.
        foreach (var ms in barcodeStreams)
        {
            ms.Dispose();
        }

        Console.WriteLine($"PDF with barcode grid saved to: {outputPdf}");
    }
}