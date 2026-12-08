// Title: Generate ITF‑6 barcode with custom X‑dimension and border, save as PNG
// Description: This example creates an ITF‑6 barcode, sets the X‑dimension to 3 pixels, applies a bar border style, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using BarcodeGenerator, EncodeTypes, and Parameters classes. Typical scenarios include creating barcodes for product labeling, inventory tracking, and packaging. Developers often need to customize visual properties such as X‑dimension and border style before exporting to common image formats.
// Prompt: Generate ITF‑6 barcode, set Parameters.Barcode.XDimension.Pixels to 3, frame style ITF14BorderType.Bar, and save PNG.
// Tags: itf6, barcode, generation, png, xdimension, border, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an ITF‑6 barcode with specific visual settings and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates output directory, configures the barcode generator,
    /// sets X‑dimension and border style, saves the barcode image, and writes the result path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");

        // Ensure the output directory exists.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full file path for the PNG image.
        string outputPath = Path.Combine(outputDir, "ITF6.png");

        // Initialize the barcode generator for ITF‑6 symbology with the data "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF6, "123456"))
        {
            // Set the X‑dimension (module width) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Apply a bar border style to the ITF barcode.
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.Bar;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"ITF‑6 barcode saved to: {outputPath}");
    }
}