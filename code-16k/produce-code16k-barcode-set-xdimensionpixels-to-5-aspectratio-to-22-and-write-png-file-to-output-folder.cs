// Title: Generate Code16K barcode with custom dimensions and save as PNG
// Description: Demonstrates creating a Code16K barcode, setting its X-dimension and aspect ratio, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as XDimension and aspect ratio using the BarcodeGenerator class. Typical use cases include generating high‑density linear barcodes for inventory or shipping labels, where precise sizing is required. Developers often need to customize dimensions and export the barcode to common image formats like PNG.
// Prompt: Produce a Code16K barcode, set XDimension.Pixels to 5, AspectRatio to 22, and write PNG file to output folder.
// Tags: code16k, barcode, generation, xdimension, aspectratio, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code16K barcode with custom X-dimension and aspect ratio,
/// then saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, configures the barcode,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    static void Main(string[] args)
    {
        // Determine output folder path relative to the current directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        // Ensure the output directory exists.
        Directory.CreateDirectory(outputDir);
        // Full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "Code16K.png");

        // Initialize barcode generator for Code16K symbology with sample text.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.Code16K, "Aspose.Barcode"))
        {
            // Set the X-dimension (module width) to 5 pixels.
            gen.Parameters.Barcode.XDimension.Pixels = 5;
            // Adjust the aspect ratio for Code16K to 22 (float).
            gen.Parameters.Barcode.Code16K.AspectRatio = 22f;
            // Save the generated barcode as a PNG image.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}