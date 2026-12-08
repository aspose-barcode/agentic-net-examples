// Title: Generate QR barcode with custom display text and save as PNG
// Description: Demonstrates creating a QR code, customizing the displayed text, positioning it below the symbol, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use BarcodeGenerator with EncodeTypes.QR, configure CodeTextParameters (TwoDDisplayText and Location), and export the barcode to common image formats. Developers often need to embed QR codes in applications while showing human‑readable text, and this pattern shows the typical API usage for such scenarios.
// Prompt: Generate a QR barcode from valid supplied payload data, set CodeTextParameters.TwoDDisplayText to "Sample", then save PNG. Use CodeLocation.Below for the displayed replacement text.
// Tags: qr, barcode, generation, png, aspose.barcode, codetextparameters, displaytext, codelocation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a QR barcode with custom display text and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures display text and location, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define output file path
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr.png");

        // Ensure the directory exists
        string outputDir = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Generate QR barcode with payload
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello World"))
        {
            // Replace displayed text with custom string
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "Sample";

            // Position the replacement text below the barcode
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Save as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"QR barcode saved to: {outputPath}");
    }
}