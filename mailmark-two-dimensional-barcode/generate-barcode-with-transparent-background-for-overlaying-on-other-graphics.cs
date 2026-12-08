// Title: Generate Code128 barcode with transparent background
// Description: Demonstrates how to create a Code128 barcode image with a transparent background, suitable for overlaying on other graphics.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Developers often need to produce barcode images with custom styling such as transparent backgrounds for UI overlays, reports, or composite graphics. The snippet shows typical steps: setting colors, configuring parameters, and saving to PNG.
// Prompt: Generate a barcode with a transparent background for overlaying on other graphics.
// Tags: code128, barcode generation, transparent background, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code128 barcode with a transparent background using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary folder, generates the barcode, and saves it as a PNG file with a transparent background.
    /// </summary>
    static void Main()
    {
        // Determine output directory in the system temporary folder
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        // Ensure the directory exists
        Directory.CreateDirectory(outputDir);
        // Full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "barcode_transparent.png");

        // Initialize the barcode generator for Code128 with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Set the background to transparent
            generator.Parameters.BackColor = Aspose.Drawing.Color.Transparent;
            // Set the barcode bars to black
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            // Save the barcode image as PNG (supports transparency)
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}