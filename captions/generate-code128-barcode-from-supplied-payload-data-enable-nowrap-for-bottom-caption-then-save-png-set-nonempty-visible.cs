// Title: Generate Code128 Barcode with Caption and NoWrap, Save as PNG
// Description: Creates a Code128 barcode from a payload, adds a visible caption below with NoWrap enabled, and saves the image as a PNG file.
// Category-Description: This example demonstrates basic barcode generation using Aspose.BarCode. It covers creating a BarcodeGenerator, configuring caption parameters (visibility, text, NoWrap), and exporting the result to a PNG image. Developers working with barcode creation, customization of captions, and image output will find this pattern useful for generating barcodes in .NET applications.
// Prompt: Generate a Code128 barcode from supplied payload data, enable NoWrap for bottom caption, then save PNG. Set nonempty visible caption text.
// Tags: code128, barcode generation, caption, nowrap, png, aspose.barcode, .net

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a Code128 barcode with a visible caption,
/// enable NoWrap for the caption, and save the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the data to encode in the barcode.
        string payload = "1234567890";

        // Define the caption text that will appear below the barcode.
        string caption = "Sample Caption";

        // Build the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "code128.png");

        // Create a BarcodeGenerator for Code128 using the specified payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Make the caption below the barcode visible.
            generator.Parameters.CaptionBelow.Visible = true;

            // Set the caption text.
            generator.Parameters.CaptionBelow.Text = caption;

            // Prevent the caption text from wrapping onto multiple lines.
            generator.Parameters.CaptionBelow.NoWrap = true;

            // Save the generated barcode as a PNG image to the output path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}