// Title: Generate DataBar Expanded Stacked barcode with GS1 AI syntax and save as PNG
// Description: Demonstrates creating a DataBar Expanded Stacked barcode using GS1 Application Identifier syntax and exporting it to a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DatabarExpandedStacked to produce GS1‑compliant barcodes. Typical use cases include retail product labeling and inventory systems where DataBar Expanded Stacked symbols encode GTINs and other AI data. Developers often need to configure GS1 encoding, set output formats, and save images using BarCodeImageFormat.
// Prompt: Generate a DataBar Expanded Stacked barcode using GS1 AI syntax and output PNG.
// Tags: databar, expanded stacked, gs1, barcode generation, png, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a DataBar Expanded Stacked barcode with GS1 AI syntax and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DatabarExpandedStacked.png");

        // Initialize the barcode generator for DataBar Expanded Stacked symbology,
        // providing the GS1 AI formatted data string.
        using (var generator = new BarcodeGenerator(EncodeTypes.DatabarExpandedStacked, "(01)12345678901231"))
        {
            // Enforce GS1 encoding rules for DataBar symbols.
            generator.Parameters.Barcode.DataBar.AllowOnlyGS1Encoding = true;

            // Render and save the barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}