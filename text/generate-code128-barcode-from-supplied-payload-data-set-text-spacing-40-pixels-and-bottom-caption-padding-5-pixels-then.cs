// Title: Generate Code128 barcode with custom text spacing and caption, save as PNG
// Description: Creates a Code128 barcode from a payload, positions the code text below the bars with 40‑pixel spacing, adds a visible caption with bottom padding, and saves the image as PNG.
// Category-Description: This example demonstrates Aspose.BarCode generation features, focusing on customizing barcode appearance such as code‑text location, spacing, and adding captions. It uses the BarcodeGenerator, EncodeTypes, CodeLocation, and BarCodeImageFormat classes—common tools for developers who need to produce barcodes with tailored visual elements for reports, labels, or UI displays. The snippet is part of a collection showing how to adjust barcode rendering options before exporting to image formats.
// Prompt: Generate a Code128 barcode from supplied payload data, set text spacing 40 pixels and bottom caption padding 5 pixels, then save PNG. Keep CodeText visible below the bars. Set nonempty visible caption text.
// Tags: code128, barcode, generation, text-spacing, caption, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with custom text spacing and a caption, then saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures visual parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Payload to encode in the barcode
        string payload = "1234567890";

        // Determine output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Initialize the barcode generator with Code128 symbology and the payload
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Show the human‑readable code text below the barcode bars
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Set the distance between the barcode and the code text to 40 pixels
            generator.Parameters.Barcode.CodeTextParameters.Space.Pixels = 40f;

            // Enable and configure a caption displayed below the barcode
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Sample Caption";

            // Add 5 pixels of bottom padding to the caption for visual separation
            generator.Parameters.CaptionBelow.Padding.Bottom.Pixels = 5f;

            // Save the generated barcode image as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}