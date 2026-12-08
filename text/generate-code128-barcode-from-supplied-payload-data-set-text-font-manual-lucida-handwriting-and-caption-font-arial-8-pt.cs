// Title: Generate Code128 barcode with custom fonts and caption, save as PNG
// Description: Demonstrates creating a Code128 barcode from a payload string, applying a manual Lucida Handwriting font to the barcode text, adding a visible Arial caption, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Code128, configure CodeTextParameters (location, font mode, custom fonts), and add captions via CaptionBelow. Typical use cases include producing branded barcodes for product labeling, inventory, or marketing materials where custom text styling and additional captions are required. Developers often need to control font appearance, text placement, and output formats when integrating barcode creation into .NET applications.
/// Prompt: Generate a Code128 barcode from supplied payload data, set text font Manual Lucida Handwriting and caption font Arial 8 pt, then save PNG. Keep CodeText visible below the bars. Set nonempty visible caption text.
/// Tags: code128, barcode, generation, png, font, caption, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with custom text and caption fonts,
/// then saves the image as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Payload data to encode in the barcode
        string payload = "1234567890";

        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Create a BarcodeGenerator for Code128 using the supplied payload
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Show the human‑readable code text below the barcode bars
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Use a manual font for the barcode text (Lucida Handwriting, 10 pt)
            generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;
            generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "Lucida Handwriting";
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 10f;

            // Enable and configure a visible caption below the barcode
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Sample Caption";
            generator.Parameters.CaptionBelow.Font.FamilyName = "Arial";
            generator.Parameters.CaptionBelow.Font.Size.Point = 8f;

            // Save the generated barcode image as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}