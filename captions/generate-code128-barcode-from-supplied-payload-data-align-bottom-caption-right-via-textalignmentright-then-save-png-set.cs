// Title: Generate Code128 barcode with right-aligned bottom caption and save as PNG
// Description: Demonstrates creating a Code128 barcode, adding a visible bottom caption, aligning it to the right, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Code128, configure caption parameters (visibility, text, alignment), and export the barcode to common image formats. Developers often need to customize barcode appearance for labeling, packaging, or inventory systems, and this snippet shows the typical steps for such customizations.
// Prompt: Generate a Code128 barcode from supplied payload data, align bottom caption right via TextAlignment.Right, then save PNG. Set nonempty visible caption text.
// Tags: code128, barcode, caption, alignment, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with a right‑aligned bottom caption and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures caption settings, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the data to encode and the caption text.
        string payload = "1234567890";
        string caption = "Bottom Caption";

        // Determine the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Initialize the barcode generator with Code128 symbology and the payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Make the caption visible below the barcode.
            generator.Parameters.CaptionBelow.Visible = true;

            // Set the caption text.
            generator.Parameters.CaptionBelow.Text = caption;

            // Align the caption to the right side.
            generator.Parameters.CaptionBelow.Alignment = TextAlignment.Right;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}