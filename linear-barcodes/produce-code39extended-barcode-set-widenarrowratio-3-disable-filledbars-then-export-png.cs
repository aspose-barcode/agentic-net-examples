// Title: Generate Code39Extended barcode with custom ratio and no filled bars, export as PNG
// Description: Demonstrates creating a Code39FullASCII (Code 39 Extended) barcode, adjusting the wide‑narrow ratio to 3, disabling filled bars, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode appearance using the BarcodeGenerator class. Typical use cases include customizing symbology parameters such as WideNarrowRatio and FilledBars before exporting to common image formats like PNG. Developers often need these settings when integrating barcode creation into reporting, labeling, or inventory systems.
// Prompt: Produce a Code39Extended barcode, set WideNarrowRatio 3, disable FilledBars, then export PNG.
// Tags: code39, extended, barcode, generation, warrenarrowratio, filledbars, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code39Extended barcode with custom settings and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures parameters, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code39FullASCII.png");

        // Initialize the barcode generator with Code39FullASCII symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, "Sample123"))
        {
            // Set the wide-to-narrow bar ratio to 3.
            generator.Parameters.Barcode.WideNarrowRatio = 3;

            // Disable filled bars for a standard appearance.
            generator.Parameters.Barcode.FilledBars = false;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}