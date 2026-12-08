// Title: Generate Code128 barcode with top caption padding and save as PNG
// Description: Creates a Code128 barcode from a given payload, adds a visible top caption with uniform 40‑pixel padding, and saves the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to configure barcode captions, padding, and image output. It uses the BarcodeGenerator class together with EncodeTypes, BarCodeImageFormat, and the Parameters.CaptionAbove settings. Developers often need to add human‑readable text above a barcode and control its layout before exporting to common image formats.
// Prompt: Generate a Code128 barcode from supplied payload data, set top caption padding to 40 pixels uniformly, then save PNG. Set nonempty visible caption text.
// Tags: code128, barcode, caption, padding, png, aspose.barcode, generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with a visible top caption,
/// applying uniform padding, and saving the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures caption settings,
    /// and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the data to encode in the barcode.
        string payload = "1234567890";

        // Specify the output file path for the generated PNG image.
        string outputPath = "code128.png";

        // Initialize the barcode generator with Code128 symbology and the payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Make the top caption visible.
            generator.Parameters.CaptionAbove.Visible = true;

            // Set the caption text that will appear above the barcode.
            generator.Parameters.CaptionAbove.Text = "Top Caption";

            // Apply uniform 40‑pixel padding on all sides of the caption.
            generator.Parameters.CaptionAbove.Padding.Left.Pixels = 40f;
            generator.Parameters.CaptionAbove.Padding.Top.Pixels = 40f;
            generator.Parameters.CaptionAbove.Padding.Right.Pixels = 40f;
            generator.Parameters.CaptionAbove.Padding.Bottom.Pixels = 40f;

            // Save the configured barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}