// Title: Generate Code128 barcode with visible dotted border and save as PNG
// Description: Demonstrates how to create a Code128 barcode, enable a visible border with a 6‑pixel dotted style, and export the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and border customization via Parameters.Border. Typical use cases include adding visual framing to barcodes for branding or scanning reliability, and exporting to common image formats like PNG. Developers often need to adjust border visibility, thickness, and dash style when integrating barcodes into UI or printed materials.
// Prompt: Set Border.Visible true, Border.Width 6 pixels, Border.DashStyle Dot, and export barcode as PNG.
// Tags: code128, border, visibility, width, dashstyle, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates barcode generation with a visible dotted border and PNG export.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code128 barcode, configures border settings, and saves as PNG.
    /// </summary>
    static void Main()
    {
        // Determine temporary output directory and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Create a barcode generator for Code128 with the data "123456"
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Enable border visibility
            generator.Parameters.Border.Visible = true;
            // Set border width to 6 pixels
            generator.Parameters.Border.Width.Pixels = 6f;
            // Apply dotted dash style to the border
            generator.Parameters.Border.DashStyle = BorderDashStyle.Dot;

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}