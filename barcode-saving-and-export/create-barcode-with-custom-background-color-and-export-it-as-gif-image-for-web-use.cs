// Title: Generate a Code128 barcode with custom background and foreground colors and save as GIF
// Description: Demonstrates how to set a custom background color (and optional bar color) for a barcode and export it as a GIF image suitable for web usage.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical scenarios include creating branded barcodes with specific color schemes for websites or digital documents. Developers often need to customize colors and choose web‑friendly formats like GIF, PNG, or JPEG.
// Prompt: Create a barcode with custom background color and export it as a GIF image for web use.
// Tags: code128, barcode generation, custom background, gif, aspose.barcode, color customization

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates creating a Code128 barcode with a custom background color and saving it as a GIF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, applies color customizations, and writes the file to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output GIF file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "custom_bg_barcode.gif");

        // Initialize the barcode generator with Code128 symbology and the desired data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set a custom background color (light blue with full opacity)
            generator.Parameters.BackColor = Color.FromArgb(255, 200, 230, 255);

            // Optional: set a custom foreground (bar) color (blue with full opacity)
            generator.Parameters.Barcode.BarColor = Color.FromArgb(255, 0, 0, 255);

            // Save the generated barcode as a GIF image, ideal for web use
            generator.Save(outputPath, BarCodeImageFormat.Gif);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}