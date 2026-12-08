// Title: Generate a Planet barcode with custom bar heights and export to PNG
// Description: This example creates a Planet symbology barcode, customizes the full bar height and the short bar height used for postal encoding, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class. It covers setting barcode dimensions (XDimension, BarHeight) and postal-specific properties (Postal.ShortBarHeight) for the Planet symbology, a common requirement for shipping and mailing applications. Developers can use this pattern to produce high‑resolution barcode images for printing or digital distribution.
// Prompt: Create a Planet barcode, customize Postal.ShortBarHeight.Pixels to 30, and export the PNG file. Set the full BarHeight to 100 pixels.
// Tags: planet, barcode, generation, dimensions, png, aspose.barcode, postal

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates creating a Planet barcode with custom dimensions and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures dimensions, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the PNG file
        string outputPath = Path.Combine(outputDir, "PlanetBarcode.png");

        // Initialize the barcode generator with Planet symbology and the data to encode
        using (var generator = new BarcodeGenerator(EncodeTypes.Planet, "123456"))
        {
            // Set the module width (X dimension) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Set the full bar height to 100 pixels
            generator.Parameters.Barcode.BarHeight.Pixels = 100f;

            // Customize the short bar height for postal encoding to 30 pixels
            generator.Parameters.Barcode.Postal.ShortBarHeight.Pixels = 30f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}