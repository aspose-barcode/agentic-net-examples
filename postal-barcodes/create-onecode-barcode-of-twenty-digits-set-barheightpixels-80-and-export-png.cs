// Title: Generate OneCode barcode with 20 digits and export as PNG
// Description: This example creates a OneCode barcode containing a 20‑digit numeric string, sets the bar height to 80 pixels, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode generation for OneCode symbology. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to configure barcode parameters such as auto‑size mode and bar height, then exports the result. Ideal for developers needing quick creation of high‑density barcodes for inventory, tracking, or data encoding scenarios.
// Prompt: Create a OneCode barcode of twenty digits, set BarHeight.Pixels 80, and export PNG.
// Tags: onecode, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a OneCode barcode with a 20‑digit value,
/// configures its visual properties, and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        // Ensure the output directory exists.
        Directory.CreateDirectory(outputDir);
        // Build the full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "OneCode20Digits.png");

        // The 20‑digit numeric string to encode in the barcode.
        string codeText = "12345678901234567890";

        // Initialize the barcode generator with OneCode symbology and the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.OneCode, codeText))
        {
            // Disable automatic sizing to allow manual control of dimensions.
            generator.Parameters.AutoSizeMode = AutoSizeMode.None;
            // Set the bar height to 80 pixels as required.
            generator.Parameters.Barcode.BarHeight.Pixels = 80;
            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"OneCode barcode saved to: {outputPath}");
    }
}