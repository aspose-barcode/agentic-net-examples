// Title: Generate a DataMatrix barcode with AutoSizeMode Interpolation and PNG output
// Description: Demonstrates how to configure Aspose.BarCode's BarcodeGenerator to use AutoSizeMode.Interpolation, set a custom image width, and save the barcode as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating the use of BarcodeGenerator, its Parameters, and AutoSizeMode settings to produce high‑quality barcodes. Typical use cases include creating DataMatrix or other symbologies with precise dimensions for printing or digital display. Developers often need to adjust size, resolution, and export format, and this snippet shows the essential API calls.
/// Prompt: Configure BarcodeGenerator to use AutoSizeMode Interpolation, set ImageWidth 400 pixels, and export PNG image.
/// Tags: datamatrix, barcode generation, autosizemode, interpolation, png, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DataMatrix barcode using Aspose.BarCode,
/// applies AutoSizeMode.Interpolation, sets a specific image width, and saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG barcode image
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Initialize the BarcodeGenerator with DataMatrix symbology and the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "ASPOSE"))
        {
            // Apply AutoSizeMode.Interpolation to improve scaling quality
            generator.Parameters.AutoSizeMode = AutoSizeMode.Interpolation;

            // Set the image width to 400 pixels (float value required by the API)
            generator.Parameters.ImageWidth.Pixels = 400f;

            // Save the generated barcode as a PNG file at the specified location
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}