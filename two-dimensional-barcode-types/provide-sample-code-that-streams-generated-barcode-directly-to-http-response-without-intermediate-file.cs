// Title: Stream Barcode Directly to HTTP Response without Temporary File
// Description: Demonstrates generating a Code128 barcode and writing the PNG image straight to an HTTP response stream, avoiding intermediate file storage.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use BarcodeGenerator with EncodeTypes and BarCodeImageFormat to produce barcodes on-the-fly. Typical use cases include web applications that need to deliver barcode images directly to clients via HTTP responses, improving performance and reducing I/O overhead. Developers often need to stream images, set response headers, and handle image data in memory.
// Prompt: Provide sample code that streams generated barcode directly to HTTP response without intermediate file.
// Tags: barcode symbology, generation, png, stream, aspnet, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode and streams it directly to a simulated HTTP response.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, writes it to a memory stream representing an HTTP response,
    /// and outputs the image size and Base64 string for demonstration purposes.
    /// </summary>
    static void Main()
    {
        // Simulate an HTTP response stream using a MemoryStream.
        using (var responseStream = new MemoryStream())
        {
            // Define the text to encode in the barcode.
            var codeText = "12345678";

            // Create a BarcodeGenerator for Code128 symbology.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Save the generated barcode image directly into the response stream as PNG.
                generator.Save(responseStream, BarCodeImageFormat.Png);
            }

            // Reset the stream position to the beginning for reading.
            responseStream.Position = 0;

            // Convert the stream contents to a byte array for further processing or output.
            byte[] imageBytes = responseStream.ToArray();

            // Output the size of the generated PNG and its Base64 representation (for demo purposes).
            Console.WriteLine($"Generated PNG size: {imageBytes.Length} bytes");
            Console.WriteLine($"Base64 PNG: {Convert.ToBase64String(imageBytes)}");
        }
    }
}