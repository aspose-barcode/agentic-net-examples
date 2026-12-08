// Title: Generate ITF‑14 barcode with custom dimensions and border
// Description: This example creates an ITF‑14 barcode, configures the X‑dimension to 3 pixels, sets a quiet‑zone coefficient of 15, applies a bar‑style frame, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation with parameter customization. It covers using BarcodeGenerator, EncodeTypes, and ITF‑specific settings such as XDimension, QuietZoneCoef, and BorderType. Ideal for developers needing to produce ITF‑14 barcodes for packaging, logistics, or retail labeling with precise visual specifications.
// Prompt: Generate ITF‑14 barcode with Parameters.Barcode.XDimension.Pixels set to 3, ITFParameters.QuietZoneCoef set to 15, frame style ITF14BorderType.Bar, and save PNG.
// Tags: itf14, barcode, generation, xdimension, quietzone, border, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an ITF‑14 barcode with custom X‑dimension,
/// quiet‑zone coefficient, and border style, then saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "ITF14_Bar.png");

        // Create a barcode generator for the ITF‑14 symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
        {
            // Set the X‑dimension (module width) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Apply a bar‑style frame around the barcode.
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.Bar;

            // Set the quiet‑zone coefficient to 15 (controls the margin around the barcode).
            generator.Parameters.Barcode.ITF.QuietZoneCoef = 15;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}