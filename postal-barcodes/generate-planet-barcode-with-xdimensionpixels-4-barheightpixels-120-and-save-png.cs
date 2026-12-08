// Title: Generate Planet Barcode and Save as PNG
// Description: Creates a Planet symbology barcode with specific dimensions and saves it as a PNG file.
// Category-Description: This example demonstrates how to use Aspose.BarCode's generation API to produce a barcode of the Planet symbology. It showcases the BarcodeGenerator class, EncodeTypes enumeration, and parameter settings such as XDimension and BarHeight. Typical use cases include creating custom barcodes for packaging, inventory, or product identification where specific size requirements are needed. Developers often need to adjust visual properties and export the result to common image formats like PNG.
// Prompt: Generate a Planet barcode with XDimension.Pixels 4, BarHeight.Pixels 120, and save PNG.
// Tags: planet, barcode, generation, png, aspose.barcode, xdimension, barheight

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Planet barcode with custom dimensions and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output folder, configures the barcode, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "PlanetBarcode.png");

        // Initialize the barcode generator with Planet symbology and sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Planet, "123456"))
        {
            // Set the X-dimension (module width) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Set the bar height to 120 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 120;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}