// Title: Generate GS1 Code 128 Barcode and Embed in PDF
// Description: Demonstrates creating a GS1 Code 128 barcode image and inserting it into a PDF file using Aspose.BarCode and Aspose.Pdf.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and Aspose.Pdf document creation category. It showcases the use of BarcodeGenerator (for barcode creation), BarCodeImageFormat (for image output), Document, Page, and Rectangle (for PDF manipulation). Typical use cases include embedding product identifiers, GS1 data, or other machine‑readable codes into printable PDFs. Developers often need to generate barcode images on‑the‑fly and place them precisely within PDF layouts.
// Prompt: Generate a GS1 Code 128 barcode, embed it in a PDF document, and save the PDF.
// Tags: gs1, code128, barcode, generation, pdf, embedding, aspose.barcode, aspose.pdf

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Pdf;

/// <summary>
/// Example program that creates a GS1 Code 128 barcode, embeds it into a PDF, and saves the result.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output PDF file path.
        string outputPdfPath = Path.Combine(Environment.CurrentDirectory, "GS1Code128.pdf");

        // GS1 Code 128 data (including Application Identifier (01) for GTIN).
        string codeText = "(01)12345678901231";

        // Use a memory stream to hold the generated barcode image.
        using (var barcodeStream = new MemoryStream())
        {
            // Generate the barcode image.
            using (var generator = new BarcodeGenerator(EncodeTypes.GS1Code128, codeText))
            {
                // Set the X-dimension (module width) to 2 pixels for better readability.
                generator.Parameters.Barcode.XDimension.Pixels = 2f;

                // Save the barcode as a PNG image into the memory stream.
                generator.Save(barcodeStream, BarCodeImageFormat.Png);
            }

            // Reset stream position to the beginning before reading.
            barcodeStream.Position = 0;

            // Create a new PDF document.
            using (var pdfDoc = new Document())
            {
                // Add a page to the PDF.
                var page = pdfDoc.Pages.Add();

                // Define the rectangle area where the barcode image will be placed.
                var rect = new Rectangle(0, 0, 300, 150);

                // Insert the barcode image into the PDF page.
                page.AddImage(barcodeStream, rect, 300, 150, true);

                // Save the PDF document to the specified path.
                pdfDoc.Save(outputPdfPath);
            }
        }

        // Inform the user where the PDF was saved.
        Console.WriteLine($"PDF saved to: {outputPdfPath}");
    }
}