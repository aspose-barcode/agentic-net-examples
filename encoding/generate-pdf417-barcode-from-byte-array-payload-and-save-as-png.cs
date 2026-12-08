// Title: Generate PDF417 barcode from byte array and save as PNG
// Description: Demonstrates creating a PDF417 barcode using a byte array as the payload and saving the resulting image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Pdf417. Developers commonly need to encode binary data into PDF417 barcodes for inventory, shipping, or document encoding scenarios, and then export the barcode to common image formats such as PNG.
// Prompt: Generate a PDF417 barcode from byte array payload and save as PNG.
// Tags: pdf417, barcode, generation, png, byte-array, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Program demonstrating PDF417 barcode generation from a byte array and saving as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and writes the PNG file.
    /// </summary>
    static void Main()
    {
        // Define the binary payload to encode.
        byte[] payload = new byte[] { 0x01, 0x02, 0xFF, 0x00, 0xAB };

        // Initialize the barcode generator for PDF417 with an empty initial code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, string.Empty))
        {
            // Set the binary payload as the code text.
            generator.SetCodeText(payload);

            // Adjust the X-dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Build the full output path in the current working directory.
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "pdf417.png");

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);

            // Output the location of the saved file.
            Console.WriteLine($"PDF417 barcode saved to: {outputPath}");
        }
    }
}