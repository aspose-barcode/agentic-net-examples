// Title: Generate QR Code and embed as Data URL in Blazor
// Description: Demonstrates creating a QR Code barcode, converting it to a PNG data URL, suitable for embedding directly in a Blazor component.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use BarcodeGenerator with QR symbology, configure parameters such as X‑Dimension and error correction level, and output the image as a Base64‑encoded data URL. Developers often need to embed barcodes in web UI frameworks like Blazor without saving files to disk, making data URLs a convenient approach. The key API classes shown are BarcodeGenerator, EncodeTypes, QRErrorLevel, and BarCodeImageFormat.
// Prompt: Generate QR Code barcode and embed it into a Blazor component as data URL.
// Tags: qr code, barcode generation, data url, base64, aspose.barcode, blazor, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates QR Code generation and conversion to a Base64 data URL for Blazor embedding.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a QR Code, encodes it as PNG, and prints a data URL.
    /// </summary>
    static void Main()
    {
        // Text to encode in the QR Code
        string codeText = "https://example.com";

        // Initialize the barcode generator with QR symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Set the size of a single module (pixel) in the QR Code
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            // Set error correction level to Medium
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

            // Create a memory stream to hold the generated PNG image
            using (var ms = new MemoryStream())
            {
                // Save the barcode image to the stream in PNG format
                generator.Save(ms, BarCodeImageFormat.Png);
                // Reset stream position to the beginning for reading
                ms.Position = 0;
                // Convert the image bytes to a Base64 string
                string base64 = Convert.ToBase64String(ms.ToArray());
                // Build the data URL for embedding in HTML/Blazor
                string dataUrl = $"data:image/png;base64,{base64}";
                // Output the data URL to the console
                Console.WriteLine(dataUrl);
            }
        }
    }
}