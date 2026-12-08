// Title: Generate Planet Barcode with Custom Bar Height and Save as PNG
// Description: This example creates a Planet symbology barcode, sets the bar height to 100 pixels, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class. Shows how to configure barcode parameters such as XDimension and BarHeight for the Planet symbology, and how to export the barcode to a PNG file. Useful for developers needing to programmatically create high‑resolution barcodes for labeling, packaging, or inventory systems.
// Prompt: Generate a Planet barcode with BarHeight.Pixels set to 100 and save as PNG image.
// Tags: planet barcode, barheight, png, aspose.barcode, barcode generation, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Planet barcode, configures its dimensions,
/// and saves it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists; create it if it does not.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full file path for the resulting PNG image.
        string outputPath = Path.Combine(outputDir, "PlanetBarcode.png");

        // Initialize the barcode generator for Planet symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Planet, "123456"))
        {
            // Set the X-dimension (module width) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Set the bar height to 100 pixels as required.
            generator.Parameters.Barcode.BarHeight.Pixels = 100;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}