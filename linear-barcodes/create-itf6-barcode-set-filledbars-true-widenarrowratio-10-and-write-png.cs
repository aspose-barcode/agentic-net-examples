// Title: Generate ITF6 Barcode with Filled Bars and Custom Ratio
// Description: Demonstrates creating an ITF6 barcode, enabling filled bars, setting a wide‑narrow ratio of 10, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode appearance using the BarcodeGenerator class. It covers setting visual properties such as FilledBars and WideNarrowRatio for common symbologies. Developers often need to customize barcode rendering for packaging, inventory, and retail applications, and this snippet shows the typical steps: instantiate BarcodeGenerator, adjust Parameters, and save to an image format.
// Prompt: Create an ITF6 barcode, set FilledBars true, WideNarrowRatio 10, and write PNG.
// Tags: itf6, barcode, generation, filledbars, widenarrowratio, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an ITF6 barcode with specific visual settings
/// and saves it as a PNG file.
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
        // Ensure the output directory exists.
        Directory.CreateDirectory(outputDir);
        // Build the full file path for the resulting PNG image.
        string outPath = Path.Combine(outputDir, "ITF6.png");

        // Create a BarcodeGenerator for the ITF6 symbology with the data "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF6, "123456"))
        {
            // Enable filled bars to produce a solid appearance.
            generator.Parameters.Barcode.FilledBars = true;
            // Set the wide-to-narrow bar ratio to 10 for a more pronounced barcode.
            generator.Parameters.Barcode.WideNarrowRatio = 10;
            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"ITF6 barcode saved to: {outPath}");
    }
}