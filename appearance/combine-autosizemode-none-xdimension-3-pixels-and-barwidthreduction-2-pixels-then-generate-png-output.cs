// Title: Generate DataMatrix barcode with custom dimensions and save as PNG
// Description: Demonstrates how to configure AutoSizeMode, XDimension, and BarWidthReduction for a DataMatrix barcode and export it to a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to customize barcode size parameters using the BarcodeGenerator class. Typical use cases include creating barcodes with precise pixel dimensions for printing or embedding in digital media. Developers often need to control auto‑sizing, module size, and bar width reduction to meet specific layout or scanning requirements.
// Prompt: Combine AutoSizeMode None, XDimension 3 pixels, and BarWidthReduction 2 pixels, then generate PNG output.
// Tags: datamatrix, autosizemode, xdimension, barwidthreduction, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides entry point for the barcode generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Creates a DataMatrix barcode with custom size settings and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator for DataMatrix symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "ASPOSE"))
        {
            // Disable automatic sizing to allow manual dimension control.
            generator.Parameters.AutoSizeMode = AutoSizeMode.None;

            // Set the module (X) dimension to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Reduce the bar width by 2 pixels for finer control over barcode appearance.
            generator.Parameters.Barcode.BarWidthReduction.Pixels = 2f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}