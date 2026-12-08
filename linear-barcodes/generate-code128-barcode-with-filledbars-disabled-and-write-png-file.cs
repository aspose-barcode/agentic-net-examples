// Title: Generate Code128 Barcode with FilledBars Disabled and Save as PNG
// Description: This example creates a Code128 barcode with the FilledBars property turned off and saves it as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation focusing on visual style customization. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce a barcode image, a common task for developers needing to embed machine‑readable data in applications while controlling appearance.
// Prompt: Generate a Code128 barcode with FilledBars disabled, and write the PNG file.
// Tags: code128, filledbars, png, barcode generation, aspose.barcode, encode types, image format

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with filled bars disabled and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file path in the current directory.
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "Code128_FilledBarsFalse.png");

        // Create a BarcodeGenerator for Code128 with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ASPOSE"))
        {
            // Disable filled bars to produce a non‑filled (hollow) barcode appearance.
            generator.Parameters.Barcode.FilledBars = false;

            // Save the generated barcode as a PNG image.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputFile}");
    }
}