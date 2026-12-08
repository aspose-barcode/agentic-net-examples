// Title: Generate Code128 Barcode with Visible Solid Border and Save as PNG
// Description: Demonstrates how to enable a visible border, set its width to 5 pixels, and apply a solid dash style when generating a Code128 barcode, then save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of the BarcodeGenerator class and its Parameters.Border settings. Typical use cases include adding visual borders to barcodes for branding or scanning requirements. Developers often need to customize border visibility, thickness, and style before exporting the barcode to common image formats.
// Prompt: Enable border visibility, set Border.Width to 5 pixels, and save barcode with solid border as PNG.
// Tags: code128, border, solid, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code128 barcode with a visible solid border and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the output directory, configures the barcode generator, and saves the barcode image.
    /// </summary>
    static void Main()
    {
        // Define output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build full path for the output PNG file
        string outputPath = Path.Combine(outputDir, "BarcodeBorderSolid.png");

        // Initialize barcode generator with Code128 symbology and data "ASPOSE"
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ASPOSE"))
        {
            // Enable border visibility
            generator.Parameters.Border.Visible = true;

            // Set border width to 5 pixels
            generator.Parameters.Border.Width.Pixels = 5f;

            // Apply solid dash style to border
            generator.Parameters.Border.DashStyle = BorderDashStyle.Solid;

            // Save barcode as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform user of saved file location
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}