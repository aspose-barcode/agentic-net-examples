// Title: Generate Code128 barcode with caption padding and save as PNG
// Description: Demonstrates creating a Code128 barcode, adding a visible caption with uniform 40‑pixel padding, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as caption visibility, text, and padding using the BarcodeGenerator class. Typical use cases include adding descriptive text to barcodes for retail, inventory, or shipping labels. Developers often need to customize caption appearance and export the barcode to common image formats like PNG.
// Prompt: Generate a Code128 barcode from supplied payload data, set bottom caption padding to 40 pixels uniformly, then save PNG. Set nonempty visible caption text.
// Tags: code128, barcode, caption, padding, png, aspose.barcode, generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Entry point for the barcode generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a Code128 barcode with a visible caption, applies uniform padding, and saves it as a PNG file.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the data to encode and the output file path.
        string payload = "1234567890";
        string outputPath = "code128.png";

        // Create a BarcodeGenerator for Code128 with the specified payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Enable the caption below the barcode and set its text.
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Sample Caption";

            // Apply uniform 40‑pixel padding on all sides of the caption.
            generator.Parameters.CaptionBelow.Padding.Left.Pixels = 40f;
            generator.Parameters.CaptionBelow.Padding.Top.Pixels = 40f;
            generator.Parameters.CaptionBelow.Padding.Right.Pixels = 40f;
            generator.Parameters.CaptionBelow.Padding.Bottom.Pixels = 40f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}