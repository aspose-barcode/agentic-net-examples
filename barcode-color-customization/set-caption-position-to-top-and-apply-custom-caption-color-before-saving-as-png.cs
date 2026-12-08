// Title: Generate Code128 barcode with top caption and custom color
// Description: Demonstrates setting a caption above the barcode, customizing its text and color, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class to modify caption parameters such as visibility, position, text, and color. Typical use cases include adding descriptive labels above barcodes for inventory, shipping, or retail applications. Developers often need to customize caption appearance to match branding or UI requirements.
// Prompt: Set the caption position to top and apply a custom caption color before saving as PNG.
// Tags: barcode, code128, caption, top, color, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Provides an entry point that creates a Code128 barcode with a top caption and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Creates the output directory, configures the barcode generator, sets caption properties,
    /// saves the image, and writes the result path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode_with_top_caption.png");

        // Ensure the directory for the output file exists.
        string dir = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Enable the caption above the barcode and set its text.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Top Caption";

            // Apply a custom color to the caption text.
            generator.Parameters.CaptionAbove.TextColor = Color.Green;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}