// Title: Embed PDF417 barcode into a PDF document at specific coordinates
// Description: Demonstrates generating a PDF417 barcode image with Aspose.BarCode and embedding it into a PDF file at defined positions using Aspose.PDF.
// Category-Description: This example belongs to the Aspose.BarCode and Aspose.PDF integration category, illustrating how to create barcode images (e.g., PDF417, QR, Code128) and place them precisely within PDF pages. Developers commonly use these APIs to add scannable barcodes to reports, invoices, or tickets, requiring control over image resolution and placement coordinates.
// Prompt: Implement feature to embed barcode image into PDF document at specified coordinates using Aspose.PDF
// Tags: pdf417, barcode, embed, pdf, aspose.barcode, aspose.pdf, image generation, coordinates

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Pdf;

/// <summary>
/// Demonstrates embedding a generated PDF417 barcode image into a PDF document at specified coordinates.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a barcode, calculates its size in PDF points, and embeds it into a new PDF file.
    /// </summary>
    static void Main()
    {
        // Define barcode image resolution (dots per inch) and placement coordinates (points)
        const int resolution = 300; // DPI
        const double leftPosition = 10.0; // points from left edge of the page
        const double topPosition = 20.0; // points from top edge of the page

        // Determine output PDF file path
        string outputPdfPath = Path.Combine(Directory.GetCurrentDirectory(), "BarcodeEmbedded.pdf");

        // Generate a PDF417 barcode image
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Aspose.Barcode Example"))
        {
            generator.Parameters.Resolution = resolution; // set image resolution

            // Render barcode to a bitmap for size calculations
            using (Aspose.Drawing.Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Save barcode image to a memory stream in PNG format
                using (var imageStream = new MemoryStream())
                {
                    generator.Save(imageStream, BarCodeImageFormat.Png);
                    imageStream.Position = 0; // reset stream position for reading

                    // Convert bitmap dimensions from pixels to PDF points (1 point = 1/72 inch)
                    double widthPoints = (bitmap.Width * 72.0) / resolution;
                    double heightPoints = (bitmap.Height * 72.0) / resolution;

                    // Calculate rectangle corners for image placement
                    double imgLeft = leftPosition;
                    double imgTop = topPosition;
                    double imgRight = imgLeft + widthPoints;
                    double imgBottom = imgTop + heightPoints;

                    // Create a new PDF document and add a page
                    using (var pdfDoc = new Document())
                    {
                        var page = pdfDoc.Pages.Add();

                        // Define rectangle in PDF coordinate system (origin at bottom-left)
                        var pdfRect = new Aspose.Pdf.Rectangle(
                            imgLeft,
                            page.Rect.Height - imgBottom,
                            imgRight,
                            page.Rect.Height - imgTop);

                        // Embed the barcode image into the PDF page at the calculated rectangle
                        page.AddImage(imageStream, pdfRect);

                        // Save the resulting PDF file
                        pdfDoc.Save(outputPdfPath);
                    }
                }
            }
        }

        // Inform the user where the PDF was saved
        Console.WriteLine($"PDF with embedded barcode saved to: {outputPdfPath}");
    }
}