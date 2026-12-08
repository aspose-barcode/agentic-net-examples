// Title: Generate ITF6 barcode and save as PNG with custom X-dimension
// Description: Demonstrates creating an ITF6 barcode using Aspose.BarCode, setting the X‑dimension to 3 points, and exporting the result as a PNG image. Useful for generating compact numeric barcodes for packaging.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension and save the barcode in a raster image format. It uses the BarcodeGenerator class with EncodeTypes.ITF6 and BarCodeImageFormat.Png, which are common for developers needing to produce ITF6 barcodes for inventory, shipping, or retail applications.
// Prompt: Produce an ITF6 barcode, set XDimension 3, export PNG.
// Tags: itf6, barcode, generation, xdimension, png, aspose.barcode, encode types, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an ITF6 barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates output folder, generates barcode, sets XDimension, saves PNG, and writes path to console.
    /// </summary>
    static void Main(string[] args)
    {
        // Define the output directory relative to the current working directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir); // Ensure the directory exists

        // Build the full file path for the resulting PNG image
        string outputPath = Path.Combine(outputDir, "ITF6.png");

        // Initialize the barcode generator for ITF6 symbology with the data "123456"
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF6, "123456"))
        {
            // Set the X-dimension (module width) to 3 points
            generator.Parameters.Barcode.XDimension.Point = 3f;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"ITF6 barcode saved to: {outputPath}");
    }
}