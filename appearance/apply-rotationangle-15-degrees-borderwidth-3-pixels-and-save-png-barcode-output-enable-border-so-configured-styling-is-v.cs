// Title: Generate a Code128 barcode with rotation and border, saved as PNG
// Description: Demonstrates how to create a Code128 barcode, apply a 15‑degree rotation, enable a 3‑pixel border, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and image formatting options. Typical use cases include customizing barcode appearance for print or web display, where rotation and border styling are required. Developers often need to adjust visual properties such as rotation angle, border visibility, and output format when integrating barcodes into applications.
// Prompt: Apply RotationAngle 15 degrees, Border.Width 3 pixels, and save PNG barcode output. Enable the border so the configured styling is visible.
// Tags: code128, rotation, border, png, aspose.barcode, barcodegeneration

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates barcode generation with rotation and border styling using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code128 barcode, applies a 15° rotation, sets a 3‑pixel visible border, and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG file
        string outputPath = Path.Combine(outputDir, "Barcode_Rotation15_Border3.png");

        // Initialize the barcode generator with Code128 symbology and the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ASPOSE"))
        {
            // Enable the border and set its width to 3 pixels
            generator.Parameters.Border.Visible = true;
            generator.Parameters.Border.Width.Pixels = 3f;

            // Apply a rotation of 15 degrees to the barcode image
            generator.Parameters.RotationAngle = 15f;

            // Save the barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}