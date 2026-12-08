// Title: Generate Code128 barcode with right-aligned caption and save as PNG
// Description: Creates a Code128 barcode from a given payload, adds a visible caption above the barcode aligned to the right, and saves the result as a PNG image.
// Category-Description: This example demonstrates basic barcode generation using Aspose.BarCode. It covers creating a BarcodeGenerator, configuring caption parameters such as visibility, text, and alignment, and exporting the barcode to a PNG file. Developers working with barcode creation, customization, and image output can use these patterns for various symbologies and formats.
// Prompt: Generate a Code128 barcode from supplied payload data, align top caption right via TextAlignment.Right, then save PNG. Set nonempty visible caption text.
// Tags: code128, barcode generation, caption alignment, png output, aspose.barcode, encode types, textalignment

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with a right-aligned caption and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures caption, and saves the image.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the data to encode and the caption text.
        string payload = "1234567890";
        string captionText = "Sample Caption";

        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Initialize the barcode generator with Code128 symbology and the payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Make the caption above the barcode visible and set its text.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = captionText;

            // Align the caption to the right side of the barcode.
            generator.Parameters.CaptionAbove.Alignment = TextAlignment.Right;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}