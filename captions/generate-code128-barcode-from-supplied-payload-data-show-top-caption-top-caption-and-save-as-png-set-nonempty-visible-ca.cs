// Title: Generate Code128 barcode with top caption and save as PNG
// Description: This example creates a Code128 barcode from a given payload, adds a visible caption above the barcode, and writes the result to a PNG file.
// Category-Description: Demonstrates Aspose.BarCode generation features such as encoding data, customizing caption appearance, and exporting images. It uses the BarcodeGenerator class with EncodeTypes, Parameters.CaptionAbove, and BarCodeImageFormat to produce a barcode image. Developers often need to add human‑readable text, adjust fonts, and save barcodes in common formats like PNG for web or print use.
// Prompt: Generate a Code128 barcode from supplied payload data, show top caption "Top Caption" and save as PNG. Set nonempty visible caption text.
// Tags: code128, barcode, caption, png, aspose.barcode, generation

using System;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with a top caption and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures the caption, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Payload data to encode in the barcode
        string payload = "1234567890";

        // Destination file path for the generated PNG image
        string outputPath = "code128_topcaption.png";

        // Initialize the barcode generator with Code128 symbology and the payload
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Enable the caption above the barcode and set its text
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Top Caption";

            // Set the caption font size (points)
            generator.Parameters.CaptionAbove.Font.Size.Point = 14f;

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}