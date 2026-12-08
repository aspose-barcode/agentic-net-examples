// Title: Generate Code128 barcode with left-aligned top caption and save as PNG
// Description: This example creates a Code128 barcode, adds a visible caption above it, aligns the caption to the left, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode generation features, focusing on barcode parameters such as captions, alignment, and image output. The example uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, which are commonly employed when developers need to customize barcode appearance and export formats in .NET applications.
// Prompt: Build a barcode, align the top caption left using CaptionAbove.Alignment = TextAlignment.Left, and save PNG. Use a nonempty visible caption.
// Tags: code128, barcode, caption, alignment, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with a left‑aligned caption above it and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "barcode.png");

        // Create a BarcodeGenerator for Code128 with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Enable the caption above the barcode and set its text.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Top Caption";

            // Align the caption to the left side.
            generator.Parameters.CaptionAbove.Alignment = TextAlignment.Left;

            // Save the generated barcode image as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}