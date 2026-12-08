// Title: Generate DataMatrix barcode with transparent PNG background
// Description: Creates a DataMatrix barcode, sets a transparent background, and saves it as a PNG file suitable for overlay use.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to configure barcode appearance (background and bar colors) and export the image in a format that supports transparency. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, which are commonly employed by developers needing custom‑styled barcodes for UI overlays, reports, or composite graphics.
// Prompt: Save generated DataMatrix barcode as PNG file with transparent background for overlay usage.
// Tags: datamatrix, barcode, transparent background, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a DataMatrix barcode with a transparent background
/// and saving it as a PNG file for overlay scenarios.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures colors,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Create a temporary directory to store the generated image
        string tempDir = Path.Combine(Path.GetTempPath(), "DataMatrixDemo");
        Directory.CreateDirectory(tempDir);

        // Define the full output file path
        string outputPath = Path.Combine(tempDir, "DataMatrixTransparent.png");

        // Text to encode in the DataMatrix barcode
        string codeText = "Aspose";

        // Initialize the barcode generator with DataMatrix symbology
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, codeText))
        {
            // Set the background to transparent so the PNG can be overlaid
            generator.Parameters.BackColor = Color.Transparent;

            // Optionally set the bar (module) color; default is black
            generator.Parameters.Barcode.BarColor = Color.Black;

            // Save the barcode as a PNG file that preserves transparency
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}