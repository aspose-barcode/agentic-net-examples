// Title: Generate Code128 PNG barcode with custom dimensions and padding
// Description: Demonstrates how to generate a Code128 barcode image in PNG format while applying bar width reduction, custom X-dimension, and bottom padding.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to create barcodes. Typical scenarios include producing printable labels, inventory tags, and product packaging graphics where precise sizing and spacing are required. Developers often need to adjust dimensions, padding, and rendering options to meet layout specifications.
// Prompt: Apply BarWidthReduction 6 pixels, set Padding.Bottom 12 pixels, and generate PNG barcode image. Use XDimension 10 pixels and AutoSizeMode.None.
// Tags: code128, barcode, generation, png, xdimension, barwidthreduction, padding, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code128 barcode PNG image with specific size and padding settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and saves it to the Output folder.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG file
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Initialize the barcode generator with Code128 symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Disable automatic sizing to use explicit dimensions
            generator.Parameters.AutoSizeMode = AutoSizeMode.None;

            // Set the X-dimension (module width) to 10 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            // Reduce the bar width by 6 pixels for visual adjustment
            generator.Parameters.Barcode.BarWidthReduction.Pixels = 6f;

            // Add 12 pixels of padding to the bottom of the barcode
            generator.Parameters.Barcode.Padding.Bottom.Pixels = 12f;

            // Save the configured barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}