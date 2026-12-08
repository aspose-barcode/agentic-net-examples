// Title: Generate Transparent PNG Barcode and Embed in HTML Email
// Description: Demonstrates creating a Code128 barcode with a transparent background, saving it as a PNG, converting to Base64, and embedding it directly into an HTML email body.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating how to customize barcode appearance using the BarcodeGenerator class, set background transparency, and produce image data suitable for embedding in HTML or email content. Developers often need to generate barcodes on the fly and include them in communications without storing temporary files, making use of MemoryStream, BarCodeImageFormat, and base64 encoding.
// Prompt: Configure barcode to use transparent background, then embed generated PNG into an HTML email body.
// Tags: code128, transparent background, png, html email, base64, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with a transparent background,
/// encodes it as a PNG image, and embeds the image into an HTML string suitable for email bodies.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, converts it to a Base64 string,
    /// and writes the resulting HTML to the console.
    /// </summary>
    static void Main()
    {
        // The text to encode in the barcode.
        const string codeText = "1234567890";

        // Initialize the barcode generator with Code128 symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Set the barcode background to transparent.
            generator.Parameters.BackColor = Color.Transparent;

            // Optional: explicitly set the bar (foreground) color to black (default).
            generator.Parameters.Barcode.BarColor = Color.Black;

            // Save the barcode image to a memory stream in PNG format.
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);

                // Convert the image bytes to a Base64 string for embedding.
                byte[] imageBytes = ms.ToArray();
                string base64 = Convert.ToBase64String(imageBytes);

                // Build an HTML snippet that includes the barcode as an inline image.
                string html = $"<html><body><img src=\"data:image/png;base64,{base64}\" alt=\"Barcode\"/></body></html>";

                // Output the HTML to the console (or capture it for email sending).
                Console.WriteLine(html);
            }
        }
    }
}