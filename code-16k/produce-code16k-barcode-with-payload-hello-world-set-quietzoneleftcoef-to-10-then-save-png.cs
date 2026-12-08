// Title: Generate Code16K barcode and save as PNG with custom quiet zone
// Description: Creates a Code16K barcode containing the text "HELLO WORLD", configures the left quiet zone coefficient, and saves the image as a PNG file.
// Category-Description: This example belongs to the barcode generation category of Aspose.BarCode for .NET. It demonstrates how to configure barcode parameters such as X‑Dimension and quiet‑zone coefficients using the BarcodeGenerator class, a common requirement when customizing barcode appearance for printing or display. Developers often need to generate various symbologies, adjust sizing, and export to image formats like PNG, JPEG, or SVG.
// Prompt: Produce a Code16K barcode with payload "HELLO WORLD", set QuietZoneLeftCoef to 10, then save PNG.
// Tags: code16k, barcode, generation, png, quietzone, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code16K barcode with a custom quiet zone and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures parameters, and writes the output file.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        // Ensure the output directory exists.
        Directory.CreateDirectory(outputDir);
        // Build the full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "Code16K_HelloWorld.png");

        // Initialize the barcode generator with the Code16K symbology and the desired payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, "HELLO WORLD"))
        {
            // Set the X dimension (module width) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            // Configure the left quiet zone coefficient as required.
            generator.Parameters.Barcode.Code16K.QuietZoneLeftCoef = 10;
            // Optionally set the right quiet zone coefficient to match the left side.
            generator.Parameters.Barcode.Code16K.QuietZoneRightCoef = 10;
            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}