// Title: Generate Code128 Barcode with Top Caption and NoWrap, Save as PNG
// Description: This example creates a Code128 barcode, adds a visible top caption without line breaks, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation with caption customization. The example uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to produce a barcode image, configure caption visibility, text, and wrapping behavior. Typical use cases include adding descriptive labels above barcodes for printing or display, where developers need to control caption layout and output format.
// Prompt: Create a barcode, disable line breaks in the top caption by setting CaptionAbove.NoWrap to true, then save PNG. Use a nonempty visible caption.
// Tags: code128, caption, nowrap, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with a top caption,
/// disables line wrapping for the caption, and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the output PNG file.
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Create a BarcodeGenerator for Code128 with the data "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Enable the top caption and set its text.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Top Caption";

            // Disable line wrapping in the top caption to keep it on a single line.
            generator.Parameters.CaptionAbove.NoWrap = true;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}