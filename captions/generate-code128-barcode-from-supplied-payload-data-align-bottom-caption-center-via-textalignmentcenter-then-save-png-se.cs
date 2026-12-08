// Title: Generate Code128 barcode with centered caption and save as PNG
// Description: This example creates a Code128 barcode from a given payload, adds a visible caption below the barcode, aligns the caption to the center, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode generation features such as encoding data, customizing caption appearance, and exporting to image formats. It uses the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, which are commonly employed when developers need to produce barcodes with additional text for labeling, packaging, or inventory systems. The example shows typical steps for setting caption visibility, text, alignment, and saving the barcode image.
// Prompt: Generate a Code128 barcode from supplied payload data, align bottom caption center via TextAlignment.Center, then save PNG. Set nonempty visible caption text.
// Tags: code128, barcode, caption, alignment, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with a centered caption and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the data to encode in the barcode.
        string payload = "1234567890";

        // Define the caption text that will appear below the barcode.
        string caption = "Sample Caption";

        // Build the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Initialize the barcode generator with Code128 symbology and the payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Make the caption visible.
            generator.Parameters.CaptionBelow.Visible = true;

            // Set the caption text.
            generator.Parameters.CaptionBelow.Text = caption;

            // Align the caption to the center.
            generator.Parameters.CaptionBelow.Alignment = TextAlignment.Center;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}