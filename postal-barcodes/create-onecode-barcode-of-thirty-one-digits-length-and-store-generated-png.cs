// Title: Generate a 31‑digit OneCode barcode and save as PNG
// Description: Demonstrates creating a OneCode barcode containing thirty‑one numeric characters and storing the result as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.OneCode. Typical use cases include encoding long numeric strings for inventory, tracking, or authentication purposes. Developers often need to configure dimensions and output format before saving the barcode image.
// Prompt: Create a OneCode barcode of thirty‑one digits length and store the generated PNG.
// Tags: onecode, barcode, generation, png, aspnet, aspose.barcode, encode-types, dimensions

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a OneCode barcode with a 31‑digit numeric string and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its appearance, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the barcode content (31 digits)
        string codeText = "1234567890123456789012345678901";

        // Determine the output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "OneCode31Digits.png");

        // Initialize the generator with OneCode symbology and the specified text
        using (var generator = new BarcodeGenerator(EncodeTypes.OneCode, codeText))
        {
            // Set the X-dimension (module width) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Set the barcode height in pixels
            generator.Parameters.Barcode.BarHeight.Pixels = 50;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"OneCode barcode saved to: {outputPath}");
    }
}