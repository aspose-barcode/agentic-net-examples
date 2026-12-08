// Title: Generate Code128 barcode with left-aligned code text and right-aligned top caption saved as PNG
// Description: This example creates a Code128 barcode from a payload string, shows the code text below the bars left‑aligned, adds a visible top caption aligned to the right, and writes the result to a PNG file.
// Category-Description: Demonstrates Aspose.BarCode generation techniques such as setting barcode symbology, positioning code text, and adding captions. The example uses BarcodeGenerator, EncodeTypes, CodeLocation, TextAlignment and BarCodeImageFormat to customize appearance, a common requirement when integrating barcodes into reports, labels, or UI graphics. Developers looking for quick ways to control text layout and export formats will find this pattern useful.
// Prompt: Generate a Code128 barcode from supplied payload data, align text left and top caption right, then save PNG. Keep CodeText visible below the bars. Set nonempty visible caption text.
// Tags: code128, barcode, text-alignment, caption, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Code128 barcode with custom text alignment and a top caption, then saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that builds the barcode, configures text and caption settings, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Payload data to encode in the barcode
        string payload = "1234567890";

        // Text to display as a caption above the barcode
        string captionText = "Top Caption";

        // Determine output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Create a barcode generator for Code128 symbology with the given payload
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Make the code text visible below the bars and align it to the left
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;
            generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Left;

            // Enable the top caption, set its text, and align it to the right
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = captionText;
            generator.Parameters.CaptionAbove.Alignment = TextAlignment.Right;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}