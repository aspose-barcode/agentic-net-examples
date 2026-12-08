// Title: Export Barcode Image to PDF with Preserved Size and Resolution
// Description: Generates a Code128 barcode, configures its resolution, converts it to a PNG image, and embeds the image into a PDF document while maintaining the original size and DPI.
// Category-Description: This example belongs to the Aspose.BarCode generation and Aspose.Pdf integration category. It demonstrates how to use BarcodeGenerator (Aspose.BarCode.Generation) to create barcodes, adjust rendering parameters such as resolution, and then embed the resulting bitmap into a PDF (Aspose.Pdf) with precise positioning. Developers often need to produce printable documents that contain barcodes with exact dimensions for scanning reliability.
// Prompt: Implement feature exporting generated barcode images to PDF while preserving configured size and resolution.
// Tags: barcode, code128, generation, export, pdf, aspose.barcode, aspose.pdf, resolution, size, image

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Pdf;

/// <summary>
/// Demonstrates exporting a generated barcode image to a PDF file while preserving its configured size and resolution.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, embeds it into a PDF, and saves the result.
    /// </summary>
    static void Main()
    {
        // Define rendering resolution (dpi) and image placement coordinates (points).
        const int resolution = 300;
        const int leftPos = 10;
        const int topPos = 20;

        // Determine the output PDF file path in the current working directory.
        string outputPdf = Path.Combine(Directory.GetCurrentDirectory(), "BarcodeOutput.pdf");

        // Create a barcode generator for Code128 with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Apply the specified resolution to the barcode image.
            generator.Parameters.Resolution = resolution;

            // Generate the barcode as a bitmap.
            using (Aspose.Drawing.Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Save the bitmap to a memory stream in PNG format.
                using (var imageStream = new MemoryStream())
                {
                    generator.Save(imageStream, BarCodeImageFormat.Png);
                    imageStream.Position = 0; // Reset stream position for reading.

                    // Create a new PDF document.
                    using (var pdfDoc = new Document())
                    {
                        // Add a blank page to the PDF.
                        var pdfPage = pdfDoc.Pages.Add();

                        // Convert bitmap dimensions from pixels to PDF points (1 point = 1/72 inch).
                        double imgWidthPoints = (bitmap.Width * 72.0) / resolution;
                        double imgHeightPoints = (bitmap.Height * 72.0) / resolution;

                        // Define the rectangle where the image will be placed on the PDF page.
                        var pdfRect = new Rectangle(
                            leftPos,
                            pdfPage.Rect.Height - topPos - imgHeightPoints,
                            leftPos + imgWidthPoints,
                            pdfPage.Rect.Height - topPos);

                        // Insert the image stream into the PDF at the calculated rectangle.
                        pdfPage.AddImage(imageStream, pdfRect);

                        // Save the PDF document to the specified file.
                        pdfDoc.Save(outputPdf);
                    }
                }
            }
        }

        // Inform the user where the PDF has been saved.
        Console.WriteLine($"PDF saved to {outputPdf}");
    }
}