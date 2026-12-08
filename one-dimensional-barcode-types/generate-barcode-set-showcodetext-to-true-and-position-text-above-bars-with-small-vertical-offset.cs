// Title: Generate Code128 barcode with text displayed above the bars
// Description: This example creates a Code128 barcode, enables the human‑readable code text, positions it above the barcode with a small vertical offset, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode generation features, focusing on barcode visual customization. It uses the BarcodeGenerator class with EncodeTypes, CodeLocation, and CodeTextParameters to control text display. Typical use cases include creating printable labels, inventory tags, or product packaging where readable text must appear alongside the barcode. Developers often need to adjust text position, font, and spacing to meet branding or regulatory requirements.
// Prompt: Generate a barcode, set ShowCodeText to true, and position text above bars with a small vertical offset.
// Tags: code128, barcode, generation, showcodetext, textposition, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code128 barcode with the code text shown above the bars.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures text placement, saves the image, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Build the output directory path and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Create a BarcodeGenerator for Code128 with the desired data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Enable code text and position it above the barcode with a small vertical offset
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Above;
            generator.Parameters.Barcode.CodeTextParameters.Space.Point = 5f; // vertical offset
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f; // font size

            // Optional visual settings: set bar and background colors
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}