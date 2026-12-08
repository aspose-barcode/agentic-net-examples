// Title: Generate Code128 barcode with fixed size and save as PNG
// Description: Demonstrates creating a Code128 barcode, disabling auto‑size, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class to produce barcodes with specific sizing options. Typical use cases include creating barcodes for product labeling, inventory tracking, or shipping, where a consistent image size is required. Developers often need to set AutoSizeMode, choose a symbology, and export to common image formats such as PNG.
// Prompt: Generate a Code128 barcode, set AutoSizeMode to None, and save as PNG.
// Tags: code128, barcode, autosizemode, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with AutoSizeMode disabled and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures sizing, saves the file, and writes the output path to console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Initialize the barcode generator with Code128 symbology and data "123456"
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Disable automatic size adjustment; use fixed dimensions
            generator.Parameters.AutoSizeMode = AutoSizeMode.None;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}