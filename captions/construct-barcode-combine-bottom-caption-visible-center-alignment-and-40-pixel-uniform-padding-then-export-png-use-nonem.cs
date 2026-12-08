// Title: Generate Code128 barcode with centered bottom caption and uniform padding, export as PNG
// Description: Demonstrates creating a Code128 barcode, adding a visible centered caption below the barcode, applying 40‑pixel padding on all sides of the caption, and saving the result as a PNG image.
// Category-Description: This example belongs to the barcode generation and customization category of Aspose.BarCode. It showcases how to use the BarcodeGenerator class together with the Parameters.CaptionBelow settings to modify caption visibility, alignment, and padding. Developers often need to add human‑readable text to barcodes and control its layout for printing or UI display.
// Prompt: Construct a barcode, combine bottom caption visible, center alignment, and 40‑pixel uniform padding, then export PNG. Use a nonempty visible caption.
// Tags: code128, caption, padding, png, aspose.barcode, aspose.barcode.generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Program demonstrating barcode generation with caption and padding.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code128 barcode with a centered bottom caption,
    /// applies uniform 40‑pixel padding, and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize barcode generator with Code128 symbology and data "123456"
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Enable caption below the barcode
            generator.Parameters.CaptionBelow.Visible = true;
            // Set caption text (must be non‑empty to be visible)
            generator.Parameters.CaptionBelow.Text = "Sample Caption";
            // Center the caption horizontally
            generator.Parameters.CaptionBelow.Alignment = TextAlignment.Center;
            // Apply uniform 40‑pixel padding on all sides of the caption
            generator.Parameters.CaptionBelow.Padding.Left.Pixels = 40f;
            generator.Parameters.CaptionBelow.Padding.Top.Pixels = 40f;
            generator.Parameters.CaptionBelow.Padding.Right.Pixels = 40f;
            generator.Parameters.CaptionBelow.Padding.Bottom.Pixels = 40f;

            // Save the generated barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}