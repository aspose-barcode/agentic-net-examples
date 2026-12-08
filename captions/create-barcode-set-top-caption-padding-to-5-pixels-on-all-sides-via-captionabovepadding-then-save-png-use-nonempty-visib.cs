// Title: Create Code128 barcode with top caption padding and save as PNG
// Description: Demonstrates generating a Code128 barcode, adding a visible top caption, applying uniform 5‑pixel padding around the caption, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes, configure caption parameters via Parameters.CaptionAbove, and adjust padding using the Padding properties. Typical use cases include adding descriptive text above barcodes for labeling, inventory, or shipping applications. Developers often need to customize caption visibility, text, and spacing to meet layout requirements.
// Prompt: Create a barcode, set top caption padding to 5 pixels on all sides via CaptionAbove.Padding, then save PNG. Use a nonempty visible caption.
// Tags: code128, barcode, caption, padding, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with a top caption,
/// applies uniform padding to the caption, and saves the image as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output directory in the temporary folder.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        // Ensure the output directory exists.
        Directory.CreateDirectory(outputDir);
        // Build the full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Initialize the barcode generator with Code128 symbology and data "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Make the top caption visible and set its text.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Top Caption";

            // Apply 5‑pixel padding on all sides of the top caption.
            generator.Parameters.CaptionAbove.Padding.Left.Pixels = 5f;
            generator.Parameters.CaptionAbove.Padding.Top.Pixels = 5f;
            generator.Parameters.CaptionAbove.Padding.Right.Pixels = 5f;
            generator.Parameters.CaptionAbove.Padding.Bottom.Pixels = 5f;

            // Save the generated barcode image as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}