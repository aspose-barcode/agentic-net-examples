// Title: Generate Code128 barcode with caption and uniform padding
// Description: Demonstrates creating a Code128 barcode, adding a visible caption, applying uniform 5‑pixel padding, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and caption parameters. Typical use cases include adding human‑readable text beneath barcodes with custom spacing for labeling and packaging applications. Developers often need to control caption visibility, text, and padding to meet design specifications.
// Prompt: Generate a Code128 barcode from supplied payload data, set bottom caption padding to 5 pixels uniformly, then save PNG. Set nonempty visible caption text.
// Tags: code128, barcode generation, caption, padding, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code128 barcode with a caption and uniform padding, then saves it as PNG.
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

        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Initialize the barcode generator with Code128 symbology and the payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Make the caption below the barcode visible and set its text.
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Sample Caption";

            // Apply a uniform 5‑pixel padding on all sides of the caption.
            generator.Parameters.CaptionBelow.Padding.Left.Pixels = 5;
            generator.Parameters.CaptionBelow.Padding.Top.Pixels = 5;
            generator.Parameters.CaptionBelow.Padding.Right.Pixels = 5;
            generator.Parameters.CaptionBelow.Padding.Bottom.Pixels = 5;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}