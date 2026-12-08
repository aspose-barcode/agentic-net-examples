// Title: Generate Code128 Barcode with Custom Colors and Caption, Save as BMP
// Description: Demonstrates how to set the barcode foreground color to ForestGreen, configure a visible caption with pink text, and save the result as a BMP image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating the use of BarcodeGenerator, BarcodeParameters, and CaptionParameters to customize visual appearance. Typical use cases include creating branded barcodes with specific color schemes and captions for packaging, inventory, or marketing materials. Developers often need to adjust colors, add captions, and export to various image formats.
// Prompt: Configure BarcodeParameters.BarColor ForestGreen and CaptionParameters.TextColor Pink, generate barcode, and store BMP. Use a nonempty visible caption.
// Tags: code128, barcode, color, caption, bmp, aspose.barcode, image generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code128 barcode with custom colors and a visible caption, then saving it as a BMP file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, applies visual customizations, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.bmp");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Set the barcode's foreground (bars) color to ForestGreen.
            generator.Parameters.Barcode.BarColor = Color.ForestGreen;

            // Enable the caption above the barcode, set its text, and apply pink text color.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Sample Caption";
            generator.Parameters.CaptionAbove.TextColor = Color.Pink;

            // Save the generated barcode image as a BMP file.
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}