// Title: Generate Code128 Barcode with Custom Height and Unfilled Bars
// Description: Demonstrates creating a Code128 barcode, setting the bar height to 55 pixels, disabling filled bars, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode appearance using the BarcodeGenerator class. It covers setting size parameters, visual styles such as FilledBars, and exporting to common image formats. Developers working with barcode creation for labeling, inventory, or packaging often need to customize dimensions and visual rendering, making this pattern a typical use case.
// Prompt: Create a Code128 barcode, set BarHeight 55, disable FilledBars, and save PNG.
// Tags: code128, barcode, generation, barheight, filledbars, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with custom height and unfilled bars, then saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the output folder, generates the barcode, and writes the file path to the console.
    /// </summary>
    static void Main()
    {
        // Determine output directory and ensure it exists
        string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDirectory);

        // Build full path for the PNG file
        string outputPath = Path.Combine(outputDirectory, "code128.png");

        // Initialize barcode generator with Code128 symbology and data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Disable automatic sizing to use explicit dimensions
            generator.Parameters.AutoSizeMode = AutoSizeMode.None;

            // Set bar height to 55 pixels
            generator.Parameters.Barcode.BarHeight.Pixels = 55f;

            // Turn off filled bars to render bars as outlines
            generator.Parameters.Barcode.FilledBars = false;

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform user of saved location
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}