// Title: Generate Code128 barcode with centered bottom caption and save as PNG
// Description: This example creates a Code128 barcode, adds a visible caption below it, centers the caption, and exports the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation with caption customization. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce a barcode image, a common task for developers needing to embed machine‑readable data with human‑readable text in applications such as inventory, shipping, or ticketing.
// Prompt: Construct a barcode, align the bottom caption center using CaptionBelow.Alignment = TextAlignment.Center, then export PNG. Use a nonempty visible caption.
// Tags: code128, caption, alignment, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with a centered caption below and saves it as a PNG image.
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

        // Build the full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Create a barcode generator for Code128 with the specified data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Enable and configure the caption that appears below the barcode.
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Bottom Caption";
            generator.Parameters.CaptionBelow.Alignment = TextAlignment.Center;
            generator.Parameters.CaptionBelow.Font.Size.Point = 12f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}