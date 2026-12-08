// Title: Generate OneCode barcode with 20 digits and export as PNG
// Description: This example creates a OneCode barcode containing a 20‑digit numeric string, sets the X‑dimension to 2 pixels, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode generation of OneCode symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and barcode parameters such as XDimension, followed by saving the result in a common image format. Developers working with barcode creation, customization, and image export will find this pattern useful for automating barcode production in .NET applications.
// Prompt: Create a OneCode barcode of twenty digits, set XDimension.Pixels 2, and export PNG.
// Tags: onecode, barcode, generation, png, xdimension, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a OneCode barcode, configures its X‑dimension,
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG file.
        string outputPath = Path.Combine(outputDir, "OneCode20Digits.png");

        // The 20‑digit data to encode in the OneCode barcode.
        string codeText = "12345678901234567890";

        // Initialize the barcode generator with OneCode symbology and the data.
        using (var generator = new BarcodeGenerator(EncodeTypes.OneCode, codeText))
        {
            // Set the X‑dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"OneCode barcode saved to: {outputPath}");
    }
}