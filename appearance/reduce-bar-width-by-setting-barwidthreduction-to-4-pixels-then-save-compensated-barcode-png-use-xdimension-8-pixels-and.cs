// Title: Reduce barcode bar width using BarWidthReduction and save as PNG
// Description: Demonstrates reducing the bar width of a Code128 barcode by 4 pixels while using an XDimension of 8 pixels and disabling auto‑sizing, then saving the compensated barcode as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to customize barcode dimensions with the BarcodeGenerator class. It covers typical use cases such as setting XDimension, BarWidthReduction, and AutoSizeMode to achieve precise visual control over generated barcodes. Developers often need these settings when integrating barcodes into printed materials or UI elements where exact sizing is required.
// Prompt: Reduce bar width by setting BarWidthReduction to 4 pixels, then save the compensated barcode PNG. Use XDimension 8 pixels and AutoSizeMode.None.
// Tags: code128, barwidthreduction, xdimension, autosizemode, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a Code128 barcode with custom dimensions and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Configures barcode parameters, generates the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define and create the output directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);
        string outPath = Path.Combine(outputDir, "CompensatedBarcode.png");

        // Initialize the barcode generator with Code128 symbology and sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Disable automatic sizing to allow manual dimension control.
            generator.Parameters.AutoSizeMode = AutoSizeMode.None;

            // Set the X dimension (width of the narrowest bar) to 8 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 8f;

            // Reduce the bar width by 4 pixels for compensation.
            generator.Parameters.Barcode.BarWidthReduction.Pixels = 4f;

            // Save the generated barcode as a PNG file.
            generator.Save(outPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outPath}");
    }
}