// Title: Generate GS1 Code 128 barcode and return as Base64 string
// Description: This example creates a GS1 Code 128 barcode, saves it as a PNG image in a memory stream, and outputs the image bytes as a Base64 string, demonstrating how to return barcode images from an API.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for GS1 Code 128 symbology using the BarcodeGenerator class. Typical scenarios include creating product identifiers (GTIN) for e‑commerce or inventory systems, where developers need to generate barcode images on‑the‑fly and send them over HTTP. The example shows configuring barcode parameters, saving to a MemoryStream, and converting to Base64 for API responses.
// Prompt: Produce a GS1 Code 128 barcode, write image bytes to a MemoryStream, and return as an API response.
// Tags: gs1,code128,barcode,generation,memorystream,api,base64,png,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 Code 128 barcode and returning it as a Base64 string.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, writes it to a memory stream, and prints the Base64 representation.
    /// </summary>
    static void Main()
    {
        // Sample GS1 Code 128 data (AI (01) with 14‑digit GTIN)
        string codeText = "(01)12345678901231";

        // Initialize the barcode generator with GS1 Code 128 symbology and the data
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1Code128, codeText))
        {
            // Optional: adjust the module (X) size for higher resolution
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Create a memory stream to hold the generated PNG image
            using (var ms = new MemoryStream())
            {
                // Save the barcode image into the memory stream in PNG format
                generator.Save(ms, BarCodeImageFormat.Png);

                // Retrieve the raw image bytes from the stream
                byte[] imageBytes = ms.ToArray();

                // Convert the image bytes to a Base64 string to simulate an API response payload
                string base64 = Convert.ToBase64String(imageBytes);
                Console.WriteLine(base64);
            }
        }
    }
}