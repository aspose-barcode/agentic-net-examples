// Title: Demonstrate AutoSizeMode selection based on DPI for barcode generation
// Description: Shows how to configure Aspose.BarCode's AutoSizeMode to None for low‑resolution (96 DPI) and Interpolation for high‑resolution (300 DPI) outputs.
// Category-Description: This example belongs to the Aspose.BarCode image rendering category, illustrating the use of BarcodeGenerator, EncodeTypes, and AutoSizeMode to control barcode scaling. Developers often need to adjust barcode size for different DPI targets, choosing interpolation for crisp high‑resolution images while disabling scaling for standard resolutions. The snippet serves as a reference for generating PNG barcodes with custom canvas dimensions.
// Prompt: Implement a method that sets AutoSizeMode based on target DPI, choosing Interpolation for high‑resolution outputs.
// Tags: barcode, autosizemode, dpi, interpolation, lowresolution, highresolution, aspose.barcode, png, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates setting AutoSizeMode based on target DPI when generating barcodes.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates low‑ and high‑resolution barcodes and saves them to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Create a temporary directory for the output images
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeAutoSizeDemo");
        Directory.CreateDirectory(outputDir);

        // Low resolution example (96 DPI) - use AutoSizeMode.None
        GenerateBarcode("LowRes", 96f, outputDir);

        // High resolution example (300 DPI) - use AutoSizeMode.Interpolation
        GenerateBarcode("HighRes", 300f, outputDir);

        // Inform the user where the files were saved
        Console.WriteLine($"Barcodes generated in: {outputDir}");
    }

    /// <summary>
    /// Generates a barcode image with the specified label and DPI, saving it to the given directory.
    /// </summary>
    /// <param name="label">Base name for the output file.</param>
    /// <param name="targetDpi">Desired resolution in dots per inch.</param>
    /// <param name="outputDir">Directory where the image will be saved.</param>
    static void GenerateBarcode(string label, float targetDpi, string outputDir)
    {
        // Build the full file path for the PNG image
        string filePath = Path.Combine(outputDir, $"{label}.png");

        // Initialize the barcode generator with DataMatrix symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "ASPOSE"))
        {
            // Configure AutoSizeMode based on the target DPI
            ConfigureAutoSizeMode(generator, targetDpi);

            // Set a fixed canvas size for interpolation mode; ignored for None mode
            generator.Parameters.ImageWidth.Pixels = 300f;
            generator.Parameters.ImageHeight.Pixels = 300f;

            // Save the generated barcode as a PNG file
            generator.Save(filePath, BarCodeImageFormat.Png);
        }
    }

    /// <summary>
    /// Sets the generator's resolution and selects the appropriate AutoSizeMode.
    /// </summary>
    /// <param name="generator">The BarcodeGenerator instance to configure.</param>
    /// <param name="targetDpi">Desired resolution in dots per inch.</param>
    static void ConfigureAutoSizeMode(BarcodeGenerator generator, float targetDpi)
    {
        // Apply the requested DPI to the generator
        generator.Parameters.Resolution = targetDpi;

        // Choose Interpolation for high‑resolution outputs, otherwise disable auto‑sizing
        if (targetDpi >= 300f)
        {
            generator.Parameters.AutoSizeMode = AutoSizeMode.Interpolation;
        }
        else
        {
            generator.Parameters.AutoSizeMode = AutoSizeMode.None;
        }
    }
}