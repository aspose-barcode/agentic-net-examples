// Title: Generate GS1 Code128 barcode with 1-pixel X-dimension and save PNG
// Description: Demonstrates how to create a GS1 Code128 barcode, set its X-dimension to 1 pixel, and export the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical use cases include creating high‑density barcodes for packaging or inventory systems where precise module sizing is required. Developers often need to adjust XDimension for compliance with printing specifications.
// Prompt: Set XDimension.Pixels to 1 for GS1 Code128 barcode and save PNG.
// Tags: gs1code128, barcode generation, xdimension, png, aspose.barcode, barcode symbology

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 Code128 barcode with a 1‑pixel X‑dimension and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its X‑dimension, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Code128.png");

        // Initialize the barcode generator with GS1 Code128 symbology and the sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1Code128, "(01)12345678901231"))
        {
            // Set the X‑dimension (module width) to 1 pixel for high‑density output.
            generator.Parameters.Barcode.XDimension.Pixels = 1f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}