// Title: Generate ITF‑14 barcode with custom border and save as PNG
// Description: Demonstrates creating an ITF‑14 barcode, applying a bar‑style frame with a 15‑pixel border thickness, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on configuring barcode appearance using the ITF parameters. It showcases the use of BarcodeGenerator, EncodeTypes, and ITF14BorderType to customize border style and thickness, a common requirement when generating shipping or packaging barcodes. Developers often need to adjust visual properties such as X‑dimension, border type, and image format for integration into product labeling workflows.
// Prompt: Generate ITF‑14 barcode with frame style ITF14BorderType.Bar, ITFParameters.BorderThickness.Pixels set to 15, and save PNG.
// Tags: itf14, barcode, generation, border, png, aspnet, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an ITF‑14 barcode with a bar‑style border and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its appearance, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF14_Bar.png");

        // Initialize the barcode generator with ITF‑14 symbology and the data to encode.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
        {
            // Set the X‑dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Apply a bar‑style frame around the ITF‑14 barcode.
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.Bar;

            // Define the border thickness as 15 pixels.
            generator.Parameters.Barcode.ITF.BorderThickness.Pixels = 15f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}