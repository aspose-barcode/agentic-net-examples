// Title: Generate GS1 Code128 barcode with custom XDimension and save as PNG
// Description: Demonstrates creating a GS1 Code128 barcode, setting the XDimension in pixels to 3, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension using the BarcodeGenerator class. Typical use cases include generating machine-readable GS1 Code128 barcodes for product labeling and inventory systems. Developers often need to customize size, format, and symbology when integrating barcode creation into .NET applications.
// Prompt: Generate a GS1 Code128 barcode with XDimension.Pixels set to 3 and save PNG.
// Tags: gs1code128, barcode generation, png, xdimension, aspose.barcode, aspose.barcode.generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Code128 barcode with a custom XDimension and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates output folder, generates the barcode, and saves the PNG file.
    /// </summary>
    static void Main()
    {
        // Determine output directory path and ensure it exists
        string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDirectory);

        // Build full path for output PNG file
        string outputPath = Path.Combine(outputDirectory, "GS1Code128.png");

        // Initialize barcode generator with GS1 Code128 symbology and data
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1Code128, "(02)04006664241007(37)1"))
        {
            // Set XDimension in pixels to 3
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Save barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform user of saved file location
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}