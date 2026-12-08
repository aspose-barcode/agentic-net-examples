// Title: Generate Code128 Barcode with Left-Aligned Caption and Save as PNG
// Description: Creates a Code128 barcode from a given payload, adds a visible caption above the barcode aligned to the left, and saves the result as a PNG image.
// Category-Description: This example demonstrates basic barcode generation using Aspose.BarCode. It showcases the BarcodeGenerator class with EncodeTypes.Code128, configuring caption parameters such as visibility, text, and alignment, and exporting the barcode to a PNG file. Developers working with barcode creation, customization of human‑readable text, and image output will find similar examples useful for quick integration.
// Prompt: Generate a Code128 barcode from supplied payload data, align top caption left via TextAlignment.Left, then save PNG. Set nonempty visible caption text.
// Tags: code128, barcode generation, caption alignment, png output, aspose.barcode, encode types, textalignment, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with a left‑aligned caption and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures the caption, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the data to encode in the barcode.
        string payload = "1234567890";

        // Define the caption text that will appear above the barcode.
        string caption = "Sample Caption";

        // Build the full output path for the PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Create a BarcodeGenerator for Code128 using the specified payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Make the caption visible.
            generator.Parameters.CaptionAbove.Visible = true;

            // Set the caption text.
            generator.Parameters.CaptionAbove.Text = caption;

            // Align the caption to the left side.
            generator.Parameters.CaptionAbove.Alignment = TextAlignment.Left;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}