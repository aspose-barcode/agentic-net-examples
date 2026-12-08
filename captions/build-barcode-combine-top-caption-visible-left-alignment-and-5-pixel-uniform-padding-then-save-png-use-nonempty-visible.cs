// Title: Generate Code128 barcode with top caption, left alignment, and uniform padding
// Description: Demonstrates creating a Code128 barcode, adding a visible top caption aligned left, applying 5‑pixel padding on all sides, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to configure barcode captions, alignment, and padding using the BarcodeGenerator class. Typical use cases include adding descriptive text to barcodes for retail labeling or inventory tracking, where developers need precise control over caption visibility, positioning, and spacing.
// Prompt: Build a barcode, combine top caption visible, left alignment, and 5‑pixel uniform padding, then save PNG. Use a nonempty visible caption.
// Tags: code128, caption, padding, png, aspose.barcode, generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code128 barcode with a visible top caption,
/// left-aligned text, uniform 5‑pixel padding, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated barcode image.
        string outputPath = "barcode.png";

        // Initialize the BarcodeGenerator with Code128 symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Enable the caption above the barcode and set its text.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Top Caption";

            // Align the caption text to the left side.
            generator.Parameters.CaptionAbove.Alignment = TextAlignment.Left;

            // Apply a uniform 5‑pixel padding on all sides of the caption.
            generator.Parameters.CaptionAbove.Padding.Left.Pixels = 5f;
            generator.Parameters.CaptionAbove.Padding.Top.Pixels = 5f;
            generator.Parameters.CaptionAbove.Padding.Right.Pixels = 5f;
            generator.Parameters.CaptionAbove.Padding.Bottom.Pixels = 5f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}