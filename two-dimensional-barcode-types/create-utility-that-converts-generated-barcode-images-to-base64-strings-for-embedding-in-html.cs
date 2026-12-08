// Title: Convert generated barcode image to Base64 string for HTML embedding
// Description: Demonstrates generating a Code128 barcode, saving it as a PNG in memory, and converting the image to a Base64 string suitable for embedding in HTML.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to create barcode images using BarcodeGenerator, store them in a MemoryStream, and transform the binary data into a Base64-encoded string. Typical use cases include embedding barcodes directly into web pages or emails without persisting image files. Developers working with barcode creation often need to output images in various formats and embed them in HTML, making this pattern a common requirement.
// Prompt: Create a utility that converts generated barcode images to Base64 strings for embedding in HTML.
// Tags: code128, generation, png, base64, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides a simple utility that generates a barcode image and outputs its Base64 representation.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates a Code128 barcode, encodes it as PNG,
    /// converts the image to a Base64 string, and writes the result to the console.
    /// </summary>
    static void Main()
    {
        // Initialize the barcode generator with Code128 symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Create a memory stream to hold the generated PNG image.
            using (var memoryStream = new MemoryStream())
            {
                // Save the barcode image into the memory stream in PNG format.
                generator.Save(memoryStream, BarCodeImageFormat.Png);

                // Retrieve the raw image bytes from the memory stream.
                byte[] imageBytes = memoryStream.ToArray();

                // Convert the image bytes to a Base64-encoded string.
                string base64String = Convert.ToBase64String(imageBytes);

                // Output the Base64 string, which can be embedded directly in HTML.
                Console.WriteLine(base64String);
            }
        }
    }
}