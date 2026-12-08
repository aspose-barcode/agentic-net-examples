// Title: Convert generated barcode image to Base64 string for HTML embedding
// Description: Demonstrates generating a Code128 barcode, saving it to a memory stream, and converting the image to a Base64 string that can be embedded directly in HTML.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, showcasing how to use BarcodeGenerator with EncodeTypes and BarCodeImageFormat to produce barcode images in memory. Developers often need to embed barcodes in web pages or emails, requiring conversion of the image to a Base64 string for data‑URI usage. The key API classes are BarcodeGenerator, EncodeTypes, BarCodeImageFormat, and standard .NET streams.
// Prompt: Implement a function that converts a generated barcode image to a Base64 string for embedding in HTML.
// Tags: barcode, code128, base64, image, html, aspnet, aspose.barcode, generation, memorystream

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates barcode generation and conversion to Base64 for HTML embedding.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code128 barcode, converts it to Base64, and writes the string to console.
    /// </summary>
    static void Main()
    {
        // Create a barcode generator for Code128 with the specified data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Use a memory stream to hold the generated PNG image
            using (MemoryStream ms = new MemoryStream())
            {
                // Save the barcode image into the memory stream in PNG format
                generator.Save(ms, BarCodeImageFormat.Png);

                // Convert the stream's bytes to a Base64 string
                byte[] imageBytes = ms.ToArray();
                string base64 = Convert.ToBase64String(imageBytes);

                // Output the Base64 string (can be used in a data URI)
                Console.WriteLine(base64);
            }
        }
    }
}