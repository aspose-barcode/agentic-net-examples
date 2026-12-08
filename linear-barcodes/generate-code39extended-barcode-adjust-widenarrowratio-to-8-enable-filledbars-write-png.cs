// Title: Generate Code39Extended Barcode with Custom Wide/Narrow Ratio and Filled Bars
// Description: This example creates a Code39Extended (Full ASCII) barcode, sets the wide-to-narrow bar ratio to 8, enables filled bars, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for the Code39Extended symbology. It showcases configuring barcode parameters such as WideNarrowRatio and FilledBars using the BarcodeGenerator class, a common requirement when customizing barcode appearance for printing or digital display. Developers working with barcode creation, formatting, and image export will find this pattern useful.
// Prompt: Generate a Code39Extended barcode, adjust WideNarrowRatio to 8, enable FilledBars, write PNG.
// Tags: code39, code39extended, barcode, generation, wide-narrow-ratio, filledbars, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code39Extended barcode with custom settings and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures parameters, and writes the output file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code39.png");

        // Initialize the barcode generator for Code39FullASCII (Code39Extended) with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, "ASPOSE"))
        {
            // Set the wide-to-narrow bar ratio to 8 for a thicker appearance.
            generator.Parameters.Barcode.WideNarrowRatio = 8;

            // Enable filled bars to produce solid black bars instead of outlines.
            generator.Parameters.Barcode.FilledBars = true;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}