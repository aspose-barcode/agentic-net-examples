// Title: Generate Code128 barcode with top caption padding and save as PNG
// Description: Creates a Code128 barcode from a given payload, adds a visible top caption with 5‑pixel padding on all sides, and saves the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to configure barcode parameters such as captions, padding, and image output. It uses the BarcodeGenerator class together with EncodeTypes, BarCodeImageFormat, and the Parameters property to customize visual aspects. Developers often need to add descriptive text above barcodes and control layout for printing or UI display, making this pattern common in inventory, shipping, and retail applications.
// Prompt: Generate a Code128 barcode from supplied payload data, set top caption padding to 5 pixels on all sides, then save PNG. Set nonempty visible caption text.
// Tags: code128, barcode, caption, padding, png, aspose.barcode, generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with a top caption, custom padding, and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures caption settings, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the data to encode in the barcode.
        string payload = "1234567890";

        // Specify the output file path for the generated PNG image.
        string outputPath = "code128.png";

        // Create a BarcodeGenerator for Code128 using the provided payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Make the top caption visible.
            generator.Parameters.CaptionAbove.Visible = true;

            // Set the caption text that will appear above the barcode.
            generator.Parameters.CaptionAbove.Text = "Top Caption";

            // Apply 5‑pixel padding on all sides of the caption.
            generator.Parameters.CaptionAbove.Padding.Left.Pixels = 5;
            generator.Parameters.CaptionAbove.Padding.Top.Pixels = 5;
            generator.Parameters.CaptionAbove.Padding.Right.Pixels = 5;
            generator.Parameters.CaptionAbove.Padding.Bottom.Pixels = 5;

            // Save the configured barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}