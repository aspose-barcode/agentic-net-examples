// Title: Generate Code128 Barcode with Visible Caption and Save as PNG
// Description: This example creates a Code128 barcode, enables a visible caption above the barcode, sets its text and font size, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation with caption customization. The example uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to configure barcode parameters, add a visible caption, and export to PNG. Useful for developers needing to embed readable text with barcodes in reports, labels, or UI.
// Prompt: Create a barcode, set CaptionAbove.Visible to true, then save PNG. Use a nonempty visible caption.
// Tags: barcode, code128, caption, png, aspose.barcode, generation, imageformat, visiblecaption

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a Code128 barcode with a visible caption and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures caption, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the output PNG file
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the data to encode
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Enable the caption above the barcode and set its text and font size
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Sample Caption";
            generator.Parameters.CaptionAbove.Font.Size.Point = 12f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}