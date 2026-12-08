// Title: Generate QR Code and embed as Base64 image in email HTML
// Description: Demonstrates creating a QR Code barcode with Aspose.BarCode, converting it to a Base64 PNG, and embedding it inline in an HTML email template.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to use BarcodeGenerator with QR symbology, adjust parameters like XDimension and error correction level, and render the barcode to an image format. Typical use cases include embedding barcodes in emails, web pages, or documents where a self‑contained image is required. Developers often need to convert the generated image to Base64 for inline display without external file references.
// Prompt: Generate QR Code barcode and embed barcode into an email template using inline base64 image.
// Tags: qr code, barcode generation, base64, html email, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates QR Code generation and embedding into an HTML email template as a Base64‑encoded PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a QR Code, converts it to Base64, builds an HTML string, and writes it to the console.
    /// </summary>
    static void Main(string[] args)
    {
        // Define the text to encode in the QR Code.
        string codeText = "Hello, World!";

        // Initialize the barcode generator with QR symbology and the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Set the size of each QR module (pixel dimension).
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Configure the error correction level (Level M provides a good balance of data capacity and resilience).
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

            // Create a memory stream to hold the generated PNG image.
            using (var ms = new MemoryStream())
            {
                // Save the QR Code image to the memory stream in PNG format.
                generator.Save(ms, BarCodeImageFormat.Png);

                // Convert the image bytes to a Base64 string for inline embedding.
                string base64 = Convert.ToBase64String(ms.ToArray());

                // Build the HTML email body with the QR Code embedded as a data URI.
                string html = $"<html><body><h1>QR Code Email</h1><img src=\"data:image/png;base64,{base64}\" alt=\"QR Code\"/></body></html>";

                // Output the generated HTML to the console (or further processing).
                Console.WriteLine(html);
            }
        }
    }
}