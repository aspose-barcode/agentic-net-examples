// Title: Generate Code128 Barcode with Top Caption and NoWrap
// Description: Creates a Code128 barcode from a payload, adds a visible top caption without line wrapping, and saves the image as PNG.
// Category-Description: This example demonstrates basic barcode generation using Aspose.BarCode. It shows how to configure the BarcodeGenerator, set caption parameters such as visibility, text, NoWrap, and font size, and export the result to a PNG file. Developers working with barcode creation, customization, and image output can use these patterns for common scenarios like labeling, inventory, and product tracking.
// Prompt: Generate a Code128 barcode from supplied payload data, enable NoWrap for top caption, then save PNG. Set nonempty visible caption text.
// Tags: code128, barcode generation, caption, nowrap, png, aspose.barcode, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with a top caption that does not wrap,
/// then saving the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures caption settings,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the data to encode in the barcode.
        string payload = "1234567890";

        // Text to display as a caption above the barcode.
        string captionText = "Top Caption";

        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Create a BarcodeGenerator for Code128 with the specified payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Make the top caption visible.
            generator.Parameters.CaptionAbove.Visible = true;

            // Set the caption text.
            generator.Parameters.CaptionAbove.Text = captionText;

            // Prevent the caption text from wrapping onto multiple lines.
            generator.Parameters.CaptionAbove.NoWrap = true;

            // Adjust the caption font size for readability.
            generator.Parameters.CaptionAbove.Font.Size.Point = 12f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}