// Title: Generate Code128 barcode with custom bottom caption and save as PNG
// Description: Creates a Code128 barcode from a payload, adds a visible bottom caption with a specific font, style, and size, then saves the image as a PNG file.
// Category-Description: This example demonstrates basic barcode generation using Aspose.BarCode. It showcases the BarcodeGenerator class together with EncodeTypes, BarCodeImageFormat, and caption customization APIs. Typical scenarios include creating printable barcodes with descriptive text for inventory, shipping, or retail applications where developers need to control caption appearance.
// Prompt: Generate a Code128 barcode from supplied payload data, change bottom caption font to Lucida Handwriting, underline, 10 pt, then save PNG. Set nonempty visible caption text.
// Tags: code128, barcode, caption, png, aspose.barcode, generation, font, underline

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates how to generate a Code128 barcode, customize the bottom caption, and save the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, applies caption settings, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the data to encode and the caption text.
        string payload = "1234567890";
        string caption = "Bottom Caption";

        // Build the full output path for the PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Create a BarcodeGenerator for Code128 with the specified payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Enable the caption below the barcode and set its text.
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = caption;

            // Customize the caption font: Lucida Handwriting, underlined, 10 points.
            generator.Parameters.CaptionBelow.Font.FamilyName = "Lucida Handwriting";
            generator.Parameters.CaptionBelow.Font.Style = FontStyle.Underline;
            generator.Parameters.CaptionBelow.Font.Size.Point = 10f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}