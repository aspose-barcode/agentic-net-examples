// Title: Generate ITF6 barcode with custom bar fill and ratio
// Description: Demonstrates creating an ITF6 barcode, disabling filled bars, setting a wide‑narrow ratio of 5, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode appearance using the BarcodeGenerator class. It shows typical use cases such as customizing bar fill and wide‑narrow ratio for ITF6 symbology, which developers often need when integrating barcode creation into .NET applications for inventory or shipping labels. The snippet highlights key API classes like BarcodeGenerator, EncodeTypes, and BarCodeImageFormat, useful for quick reference in search results.
// Prompt: Produce an ITF6 barcode, set FilledBars false, WideNarrowRatio 5, and save PNG.
// Tags: itf6, barcode, generation, filledbars, widenarrowratio, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an ITF6 barcode with custom appearance settings and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures parameters, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main(string[] args)
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF6Barcode.png");

        // Initialize the barcode generator with ITF6 symbology and the data to encode
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.ITF6, "123456"))
        {
            // Disable filled bars to produce a standard line barcode
            generator.Parameters.Barcode.FilledBars = false;

            // Set the wide‑to‑narrow bar ratio to 5 for increased bar width contrast
            generator.Parameters.Barcode.WideNarrowRatio = 5;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"ITF6 barcode saved to: {outputPath}");
    }
}