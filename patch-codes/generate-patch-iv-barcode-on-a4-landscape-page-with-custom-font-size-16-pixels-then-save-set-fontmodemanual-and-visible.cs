// Title: Generate Patch Code IV barcode on A4 landscape with custom font size
// Description: Demonstrates creating a Patch Code IV barcode, setting A4 landscape format, applying a manual font size of 16 pixels, and saving as PNG.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to configure barcode parameters such as format, font mode, and code‑text location using the BarcodeGenerator class. Typical use cases include producing printable barcodes for documents, labels, and reports where precise layout and styling are required. Developers often need to adjust page orientation, font appearance, and output image format when integrating barcode creation into .NET applications.
// Prompt: Generate Patch IV barcode on an A4 landscape page with custom font size 16 pixels, then save. Set FontMode.Manual and a visible CodeText location.
// Tags: patchcode, barcode, generation, png, a4, landscape, font, manual, codetext

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Entry point for the Patch Code IV barcode generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a Patch Code IV barcode on an A4 landscape page with a manual 16‑pixel font,
    /// positions the code text below the barcode, and saves the image as PNG.
    /// </summary>
    static void Main()
    {
        // Prepare output directory and file path
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "PatchCodeIV.png");

        // Create and configure the barcode generator
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch IV"))
        {
            // Set A4 landscape format for the barcode
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.A4_LANDSCAPE;

            // Use manual font mode and set font size to 16 pixels
            generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Pixels = 16f;

            // Make the code text visible by placing it below the barcode
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Save the generated barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Patch IV barcode saved to: {outputPath}");
    }
}