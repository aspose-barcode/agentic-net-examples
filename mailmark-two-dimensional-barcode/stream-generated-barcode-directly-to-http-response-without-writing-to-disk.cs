// Title: Stream a generated Code128 barcode directly to an HTTP response
// Description: Demonstrates creating a Code128 barcode with Aspose.BarCode, storing it in a memory stream, and writing the image bytes straight to an HTTP response without touching the file system.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class to produce barcodes in memory and stream them as HTTP responses. Typical use cases include web APIs that need to return barcode images on‑the‑fly, avoiding temporary files for performance and security. Developers often need to set appropriate response headers and write the image bytes directly to the output stream.
// Prompt: Stream the generated barcode directly to an HTTP response without writing to disk.
// Tags: barcode symbology, code128, generation, png, aspose.barcode, http streaming

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode and streams it to an HTTP response.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, prepares HTTP headers, and writes the image to the response stream.
    /// </summary>
    static void Main()
    {
        // Create a BarcodeGenerator for Code128 with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Store the generated barcode image in a memory stream in PNG format.
            using (var barcodeStream = new MemoryStream())
            {
                generator.Save(barcodeStream, BarCodeImageFormat.Png);
                // Reset stream position so it can be read from the beginning.
                barcodeStream.Position = 0;

                // Output simulated HTTP response headers.
                Console.WriteLine("Content-Type: image/png");
                Console.WriteLine("Content-Length: " + barcodeStream.Length);
                Console.WriteLine();

                // Write the image bytes directly to the standard output (acting as the HTTP body).
                using (var output = Console.OpenStandardOutput())
                {
                    barcodeStream.CopyTo(output);
                }
            }
        }
    }
}