// Title: Generate a Postal Planet Barcode with Custom Font and Save as PNG
// Description: This example creates a Planet postal barcode, applies a custom Helvetica bold font to the human‑readable text, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode generation of postal symbologies, focusing on visual customization such as font styling and image export. Uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to configure barcode parameters and render the image. Ideal for developers needing to produce printable postal barcodes with branded text appearance.
// Prompt: Generate a postal barcode with a custom font for the human‑readable text and export as PNG.
// Tags: postal barcode, custom font, png, aspose.barcode, aspose.drawing, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Planet postal barcode with a custom font and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output folder, configures barcode settings, and writes the image file.
    /// </summary>
    static void Main()
    {
        // Prepare output directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define barcode content and output file path
        string codeText = "123456";
        string outputPath = Path.Combine(outputDir, "PostalPlanetCustomFont.png");

        // Generate postal barcode (Planet) with custom font for human‑readable text
        using (var generator = new BarcodeGenerator(EncodeTypes.Planet, codeText))
        {
            // Set basic size parameters
            generator.Parameters.Barcode.XDimension.Pixels = 4;               // Width of a single module
            generator.Parameters.Barcode.BarHeight.Pixels = 50;              // Height of the main barcode bars
            generator.Parameters.Barcode.Postal.ShortBarHeight.Pixels = 20; // Height of the short bars used in postal symbology

            // Configure custom font for the human‑readable text
            generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;
            generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "Helvetica";
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f;
            generator.Parameters.Barcode.CodeTextParameters.Font.Style = FontStyle.Bold;

            // Position the human‑readable text below the barcode
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}