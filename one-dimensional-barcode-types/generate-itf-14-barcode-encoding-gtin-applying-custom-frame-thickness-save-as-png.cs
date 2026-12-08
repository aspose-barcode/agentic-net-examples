// Title: Generate ITF-14 barcode with custom frame thickness and save as PNG
// Description: Demonstrates creating an ITF‑14 barcode that encodes a GTIN, customizing the frame border thickness, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as X‑dimension, border type, and border thickness for the ITF‑14 symbology. Developers commonly use these APIs (BarcodeGenerator, EncodeTypes, ITF14BorderType, BarCodeImageFormat) to produce machine‑readable product codes for packaging and inventory systems.
// Prompt: Generate ITF‑14 barcode encoding GTIN, applying custom frame thickness, save as PNG.
// Tags: itf-14, barcode, generation, custom border, png, aspnet, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Entry point for the ITF‑14 barcode generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Creates an ITF‑14 barcode with a custom frame border and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG image.
        string outputPath = Path.Combine(outputDir, "ITF14_CustomFrame.png");

        // Initialize the barcode generator for ITF‑14 with a sample GTIN.
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
        {
            // Set the X‑dimension (module width) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Choose a frame border for the ITF‑14 barcode.
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.Frame;

            // Apply a custom border thickness in pixels.
            generator.Parameters.Barcode.ITF.BorderThickness.Pixels = 5;

            // Save the barcode image as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}