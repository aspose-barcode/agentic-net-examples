// Title: Generate QR Code barcode and output to memory stream
// Description: Demonstrates creating a QR Code barcode with Aspose.BarCode, configuring basic colors, and writing the PNG image to a MemoryStream for use in web responses.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with QR symbology. Typical use cases include generating barcodes on-the-fly for web APIs, embedding images in HTML, or returning them as HTTP responses. Developers often need to customize error correction level, colors, and output formats, then stream the result without saving to disk.
// Prompt: Generate a QR Code barcode and write image to memory stream for web response.
// Tags: qr code, barcode generation, memory stream, png, aspnet, aspose.barcode, encode types, image output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates QR Code generation and streaming the image to memory.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a QR Code, configures its appearance, and writes it to a <see cref="MemoryStream"/>.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // The data to encode in the QR Code.
        string codeText = "https://example.com";

        // Initialize the barcode generator with QR symbology and the text to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Optional QR settings: set error correction level and colors.
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;
            generator.Parameters.Barcode.BarColor = Color.Black;
            generator.Parameters.BackColor = Color.White;

            // Create a memory stream to hold the generated image.
            using (var memoryStream = new MemoryStream())
            {
                // Save the barcode image as PNG into the memory stream.
                generator.Save(memoryStream, BarCodeImageFormat.Png);

                // Reset the stream position to the beginning for downstream consumers.
                memoryStream.Position = 0;

                // Output the size of the generated image (useful for debugging or logging).
                Console.WriteLine($"QR code generated. Stream length: {memoryStream.Length} bytes.");
            }
        }
    }
}