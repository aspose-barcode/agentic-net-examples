// Title: Generate Code128 barcode with right-aligned code text and left-aligned bottom caption, saved as PNG
// Description: This example creates a Code128 barcode, aligns the barcode text to the right, adds a visible bottom caption aligned left, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode generation techniques for customizing barcode appearance, including text alignment and caption settings. Uses core classes such as BarcodeGenerator, EncodeTypes, BarCodeImageFormat, and TextAlignment. Ideal for developers who need to produce barcodes with specific layout requirements, like right‑aligned code text and custom captions, across various .NET applications.
// Prompt: Build a barcode, set code text alignment right and bottom caption alignment left, then save PNG. Use a nonempty visible caption.
// Tags: code128, barcode, text-alignment, caption, png, aspose.barcode, generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a Code128 barcode with customized text and caption alignment and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures alignment settings, and writes the output file.
    /// </summary>
    static void Main()
    {
        // Define the output file path
        string outputPath = "barcode.png";

        // Initialize the barcode generator with Code128 symbology and the desired code text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Align the barcode's code text to the right side
            generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Right;

            // Enable the bottom caption, set its text, and align it to the left
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Bottom Caption";
            generator.Parameters.CaptionBelow.Alignment = TextAlignment.Left;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}