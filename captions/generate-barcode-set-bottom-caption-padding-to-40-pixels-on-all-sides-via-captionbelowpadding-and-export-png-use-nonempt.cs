// Title: Generate Code128 barcode with bottom caption padding and export as PNG
// Description: Demonstrates how to create a Code128 barcode, enable a visible bottom caption, apply uniform 40‑pixel padding, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and caption parameters such as CaptionBelow, Padding, and visibility. Developers commonly need to customize barcode appearance with captions and spacing for branding or informational purposes. The snippet shows typical steps for configuring captions and exporting to common image formats.
// Prompt: Generate a barcode, set bottom caption padding to 40 pixels on all sides via CaptionBelow.Padding, and export PNG. Use a nonempty visible caption.
// Tags: code128, barcode, caption, padding, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates barcode generation with a padded bottom caption and PNG export.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a Code128 barcode, configures a visible bottom caption with 40‑pixel padding, and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "barcode.png");

        // Initialize the barcode generator with Code128 symbology and data "123456"
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Enable the bottom caption and set its text
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Bottom Caption";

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