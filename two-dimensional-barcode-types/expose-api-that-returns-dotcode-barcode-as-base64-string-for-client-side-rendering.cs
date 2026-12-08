// Title: Generate DotCode barcode and return as Base64 string
// Description: Demonstrates creating a DotCode barcode with Aspose.BarCode, converting the PNG image to a Base64 string for client‑side rendering.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DotCode to produce a barcode image, customize parameters such as X‑dimension and encode mode, and output the result in a common web‑friendly format. Developers often need to embed barcodes directly into HTML or JSON payloads, so converting the image to a Base64 string is a typical use case for web APIs and client‑side rendering scenarios.
// Prompt: Expose an API that returns DotCode barcode as base64 string for client‑side rendering.
// Tags: dotcode, barcode, generation, base64, aspnet, aspose.barcode, imageformat, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Provides a simple console demonstration of generating a DotCode barcode
/// and returning the image as a Base64‑encoded string suitable for client‑side rendering.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a DotCode barcode for the sample text
    /// and writes the resulting Base64 string to the console.
    /// </summary>
    static void Main()
    {
        // Sample barcode data
        string codeText = "Aspose";

        // Generate the Base64 representation of the barcode image
        string base64 = GenerateDotCodeBase64(codeText);

        // Output the Base64 string (e.g., to be consumed by a client application)
        Console.WriteLine(base64);
    }

    /// <summary>
    /// Generates a DotCode barcode image from the specified text and returns it as a Base64 string.
    /// </summary>
    /// <param name="codeText">The text to encode in the DotCode barcode.</param>
    /// <returns>Base64‑encoded PNG image of the generated barcode.</returns>
    static string GenerateDotCodeBase64(string codeText)
    {
        // Initialize the barcode generator with DotCode symbology and the provided text
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, codeText))
        {
            // Set the X‑dimension (size of the smallest element) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Use automatic encoding mode for DotCode
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Auto;

            // Save the generated barcode to a memory stream in PNG format
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);

                // Convert the memory stream to a byte array
                byte[] imageBytes = ms.ToArray();

                // Encode the byte array to a Base64 string and return it
                return Convert.ToBase64String(imageBytes);
            }
        }
    }
}