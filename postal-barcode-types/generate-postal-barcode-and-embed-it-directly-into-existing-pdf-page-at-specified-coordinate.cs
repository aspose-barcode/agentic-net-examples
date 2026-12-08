// Title: Generate and embed a Postnet barcode into a PDF
// Description: Demonstrates how to create a Postnet postal barcode image and place it on a PDF page at a specific coordinate.
// Category-Description: This example belongs to the Aspose.BarCode and Aspose.Pdf integration category. It shows how to use BarcodeGenerator (Aspose.BarCode.Generation) to produce a barcode image, convert its size to PDF points, and embed the image into a PDF document (Aspose.Pdf). Typical scenarios include adding postal barcodes to shipping labels or invoices where precise placement on a page is required. Developers often need to combine barcode generation with PDF manipulation to automate document workflows.
// Prompt: Generate a postal barcode and embed it directly into an existing PDF page at a specified coordinate.
// Tags: postnet, barcode, pdf, embed, aspose.barcode, aspose.pdf, image, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Pdf;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Postnet barcode and inserts it into a PDF document at a defined location.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, calculates its size in PDF points, and adds it to a new PDF page.
    /// </summary>
    static void Main()
    {
        // Path where the resulting PDF will be saved
        string pdfPath = "PostalBarcode.pdf";

        // Barcode configuration
        const int resolution = 300;          // DPI for barcode image generation
        const int leftPosition = 100;        // Horizontal offset from the left edge (points)
        const int bottomPosition = 200;      // Vertical offset from the bottom edge (points)
        const string postalCode = "1159628792"; // Sample Postnet code to encode

        // Initialize the barcode generator for the Postnet symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.Postnet, postalCode))
        {
            // Set image resolution (affects size and quality)
            generator.Parameters.Resolution = resolution;

            // Generate a bitmap to obtain the pixel dimensions of the barcode
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Store the barcode image in a memory stream in PNG format
                using (var barcodeStream = new MemoryStream())
                {
                    generator.Save(barcodeStream, BarCodeImageFormat.Png);
                    barcodeStream.Position = 0; // Reset stream position for reading

                    // Create a new PDF document and add a blank page
                    var pdfDoc = new Document();
                    var page = pdfDoc.Pages.Add();

                    // Convert bitmap dimensions from pixels to PDF points (1 point = 1/72 inch)
                    double widthPoints = (bitmap.Width * 72.0) / resolution;
                    double heightPoints = (bitmap.Height * 72.0) / resolution;

                    // Calculate rectangle coordinates (PDF origin is lower‑left)
                    double llx = leftPosition;                     // lower‑left X
                    double lly = bottomPosition;                   // lower‑left Y
                    double urx = leftPosition + widthPoints;       // upper‑right X
                    double ury = bottomPosition + heightPoints;    // upper‑right Y

                    // Convert to PDF coordinate system where Y=0 is at the top of the page
                    double pageHeight = page.Rect.Height;
                    var pdfRect = new Aspose.Pdf.Rectangle(
                        llx,
                        pageHeight - ury,
                        urx,
                        pageHeight - lly);

                    // Embed the barcode image into the PDF page at the calculated rectangle
                    page.AddImage(barcodeStream, pdfRect);

                    // Save the final PDF document to disk
                    pdfDoc.Save(pdfPath);
                }
            }
        }

        Console.WriteLine($"PDF with postal barcode saved to: {pdfPath}");
    }
}