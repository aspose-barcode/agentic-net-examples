// Title: Generate Code128 barcode with custom top caption and save as PNG
// Description: Creates a Code128 barcode from a supplied payload, adds a visible top caption with a specific font style, and saves the result as a PNG image.
// Category-Description: This example demonstrates Aspose.BarCode generation features, focusing on customizing barcode captions using the BarcodeGenerator class. It shows how to set caption visibility, text, font family, style, and size, then export the barcode to PNG. Developers often need to embed readable text above barcodes for labeling, packaging, or inventory systems, and this pattern illustrates the typical API usage for such scenarios.
// Prompt: Generate a Code128 barcode from supplied payload data, change top caption font to Lucida Handwriting, underline, 10 pt, then save PNG. Set nonempty visible caption text.
// Tags: code128, barcode, caption, png, aspose.barcode, generation, font

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Code128 barcode with a custom top caption and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures the caption, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the data to encode, the caption text, and the output file path.
        string payload = "Sample12345";
        string caption = "Top Caption";
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Initialize the barcode generator with Code128 symbology and the payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Make the top caption visible and set its text.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = caption;

            // Configure the caption font: Lucida Handwriting, underlined, 10 points.
            generator.Parameters.CaptionAbove.Font.FamilyName = "Lucida Handwriting";
            generator.Parameters.CaptionAbove.Font.Style = FontStyle.Underline;
            generator.Parameters.CaptionAbove.Font.Size.Point = 10f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}