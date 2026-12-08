// Title: Generate Code128 barcode into a MemoryStream for web API response
// Description: Demonstrates creating a MemoryStream, rendering a Code128 barcode into it, and preparing the stream for return from a web API endpoint.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class to produce barcodes in memory. Typical use cases include returning barcode images from ASP.NET Core controllers or Web API actions without writing to disk. Developers often need to generate PNG, JPEG, or other formats on the fly and stream them directly to clients.
// Prompt: Create a MemoryStream, render the barcode into it, and return the stream from a web API.
// Tags: barcode, code128, memorystream, web api, aspnet, aspose.barcode, generation, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates barcode generation into a memory stream suitable for returning from a web API.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a Code128 barcode, saves it as PNG into a MemoryStream, and outputs the stream length.
    /// </summary>
    static void Main()
    {
        // Initialize a memory stream that will hold the generated barcode image.
        using (MemoryStream barcodeStream = new MemoryStream())
        {
            // Create a BarcodeGenerator for Code128 symbology with the desired text.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
            {
                // Render the barcode as a PNG image directly into the memory stream.
                generator.Save(barcodeStream, BarCodeImageFormat.Png);
            }

            // Reset the stream position to the beginning so it can be read from the start.
            barcodeStream.Position = 0;

            // Example usage: display the size of the generated barcode stream.
            Console.WriteLine($"Generated barcode stream length: {barcodeStream.Length} bytes");
        }

        // In a real web API, the MemoryStream would be returned to the caller (e.g., as a FileResult).
    }
}