// Title: Enable or Disable Anti-Aliasing for Barcode Images
// Description: Demonstrates how to toggle the UseAntiAlias setting in Aspose.BarCode to produce sharper or non‑anti-aliased barcode PNG files.
// Category-Description: This example belongs to the Aspose.BarCode image rendering category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to customize barcode appearance. Developers often need to control anti-aliasing for print quality, screen display, or performance reasons. The snippet shows typical configuration steps for enabling or disabling anti-aliasing in generated barcode images.
// Prompt: Provide configuration to enable or disable anti‑aliasing on generated barcode images for sharper output.
// Tags: barcode, anti-aliasing, code128, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates Code128 barcodes with and without anti-aliasing applied.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates two PNG barcode images demonstrating the effect of the UseAntiAlias property.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory to store the generated images.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeAntiAlias_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Generate barcode with anti-aliasing enabled (default behavior).
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            generator.Parameters.UseAntiAlias = true; // Enable anti-aliasing for smoother edges.
            string path = Path.Combine(outputDir, "barcode_antiAlias.png");
            generator.Save(path, BarCodeImageFormat.Png);
            Console.WriteLine($"Saved with anti-aliasing: {path}");
        }

        // Generate barcode with anti-aliasing disabled.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            generator.Parameters.UseAntiAlias = false; // Disable anti-aliasing for a crisp, pixelated look.
            string path = Path.Combine(outputDir, "barcode_noAntiAlias.png");
            generator.Save(path, BarCodeImageFormat.Png);
            Console.WriteLine($"Saved without anti-aliasing: {path}");
        }
    }
}