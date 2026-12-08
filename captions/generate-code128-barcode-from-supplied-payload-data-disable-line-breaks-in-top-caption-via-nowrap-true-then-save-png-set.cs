// Title: Generate Code128 Barcode with Caption and NoWrap, Save as PNG
// Description: This example creates a Code128 barcode from a given payload, adds a visible caption without line wrapping, and saves the result as a PNG image.
// Category-Description: Demonstrates basic Aspose.BarCode generation operations, covering barcode creation, caption configuration, and image export. It uses the BarcodeGenerator class with EncodeTypes, and the Parameters property to set caption visibility, text, and NoWrap. Developers often need to generate barcodes with custom captions and control layout for reports, labels, or UI displays.
// Prompt: Generate a Code128 barcode from supplied payload data, disable line breaks in top caption via NoWrap true, then save PNG. Set nonempty visible caption text.
// Tags: code128, barcode, caption, nowrap, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with a caption,
/// disables line wrapping for the caption, and saves the image as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the data to encode in the barcode.
        string payload = "1234567890";

        // Text to display as a caption above the barcode.
        string captionText = "Sample Caption";

        // Build the full output path for the generated PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Create a BarcodeGenerator for Code128 using the payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Make the caption visible.
            generator.Parameters.CaptionAbove.Visible = true;

            // Set the caption text.
            generator.Parameters.CaptionAbove.Text = captionText;

            // Disable line wrapping in the caption to keep it on a single line.
            generator.Parameters.CaptionAbove.NoWrap = true;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}