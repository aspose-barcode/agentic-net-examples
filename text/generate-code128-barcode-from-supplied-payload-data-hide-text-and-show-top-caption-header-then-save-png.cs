// Title: Generate Code128 barcode with hidden text and top caption, save as PNG
// Description: This example creates a Code128 barcode from a payload, hides the human‑readable text, adds a centered caption above the barcode, and saves the result as a PNG image.
// Category-Description: Aspose.BarCode barcode generation examples demonstrating how to configure barcode appearance using the BarcodeGenerator class. Typical use cases include creating custom labeled barcodes for packaging, inventory, or shipping labels where the default code text is suppressed and a custom header is required. Developers often need to adjust text visibility, caption placement, and output formats such as PNG, JPEG, or PDF.
// Prompt: Generate a Code128 barcode from supplied payload data, hide text and show top caption "Header", then save PNG.
// Tags: code128, barcode, generation, png, aspose.barcode, caption, hide-text

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with a caption and saving it as PNG using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures appearance, and writes the image file.
    /// </summary>
    static void Main()
    {
        // Define the data to encode in the barcode.
        string payload = "ABC1234567890";

        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Initialize the barcode generator with Code128 symbology and the payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Hide the default human‑readable barcode text.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Enable and configure a caption displayed above the barcode.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Header";
            generator.Parameters.CaptionAbove.Alignment = TextAlignment.Center;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}