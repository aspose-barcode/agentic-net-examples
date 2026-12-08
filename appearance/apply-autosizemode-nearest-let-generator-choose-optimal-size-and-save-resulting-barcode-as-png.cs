// Title: Generate Code128 Barcode with AutoSizeMode Nearest and Save as PNG
// Description: Demonstrates how to create a Code128 barcode, let the generator automatically choose the optimal size using AutoSizeMode.Nearest, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and AutoSizeMode to produce barcodes with automatic sizing. Typical use cases include creating product labels, shipping tags, or any scenario where barcode dimensions must adapt to content. Developers often need to generate barcodes programmatically and export them to common image formats such as PNG.
// Prompt: Apply AutoSizeMode Nearest, let generator choose optimal size, and save resulting barcode as PNG.
// Tags: code128, autosizemode, nearest, png, barcode generation, aspose.barcode, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with automatic sizing and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, applies AutoSizeMode.Nearest, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the data to encode
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Apply AutoSizeMode.Nearest so the generator selects the optimal size automatically
            generator.Parameters.AutoSizeMode = AutoSizeMode.Nearest;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}