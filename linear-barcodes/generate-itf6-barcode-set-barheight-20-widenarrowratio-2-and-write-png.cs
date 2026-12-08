// Title: Generate ITF6 barcode and save as PNG
// Description: Demonstrates creating an ITF6 barcode with specific dimensions and saving it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class to encode data in the ITF6 symbology, adjust visual parameters such as bar height and wide‑narrow ratio, and export the result to a common image format. Developers working with barcode creation for packaging, inventory, or retail can reference this pattern for quick image output.
// Prompt: Generate an ITF6 barcode, set BarHeight 20, WideNarrowRatio 2, and write PNG.
// Tags: itf6, barcode, generation, barheight, widenarrowratio, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an ITF6 barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its appearance, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF6.png");

        // Initialize the barcode generator with ITF6 symbology and the data to encode
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF6, "123456"))
        {
            // Set the bar height to 20 pixels
            generator.Parameters.Barcode.BarHeight.Pixels = 20f;

            // Set the wide-to-narrow bar ratio to 2
            generator.Parameters.Barcode.WideNarrowRatio = 2f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"ITF6 barcode saved to: {outputPath}");
    }
}