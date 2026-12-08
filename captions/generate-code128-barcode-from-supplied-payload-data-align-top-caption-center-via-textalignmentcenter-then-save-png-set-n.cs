// Title: Generate Code128 barcode with centered top caption and save as PNG
// Description: This example creates a Code128 barcode from a given payload, adds a visible caption above the barcode, centers the caption, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class. Shows how to configure barcode parameters such as caption visibility, text, alignment, and font, then export to PNG. Useful for developers needing to embed barcodes with custom labels in reports, invoices, or packaging.
// Prompt: Generate a Code128 barcode from supplied payload data, align top caption center via TextAlignment.Center, then save PNG. Set nonempty visible caption text.
// Tags: code128, barcode generation, caption alignment, png output, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with a centered top caption and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures caption, and saves the image.
    /// </summary>
    static void Main()
    {
        // Payload data to encode in the barcode
        string payload = "1234567890";

        // Text to display as a caption above the barcode
        string captionText = "Top Caption";

        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Create a BarcodeGenerator for Code128 with the specified payload
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Make the caption above the barcode visible
            generator.Parameters.CaptionAbove.Visible = true;

            // Set the caption text
            generator.Parameters.CaptionAbove.Text = captionText;

            // Center the caption horizontally
            generator.Parameters.CaptionAbove.Alignment = TextAlignment.Center;

            // Set the caption font size to 12 points
            generator.Parameters.CaptionAbove.Font.Size.Point = 12f;

            // Save the generated barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}