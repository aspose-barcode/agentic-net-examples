// Title: Generate Patch Code III barcode as PNG with custom font size
// Description: Creates a Patch Code III barcode, sets manual font mode with a 26‑pixel font, places the code text below the symbol, and saves it as a PNG file.
// Category-Description: This example demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class. It covers setting EncodeTypes, configuring CodeTextParameters (font mode, size, and location), and exporting the result to a PNG image. Developers working with barcode creation, especially for custom visual styling and output formats, can use this pattern as a reference for similar tasks.
// Prompt: Generate Patch III barcode as separate PNG image with custom font size 26 pixels, then save. Set FontMode.Manual and a visible CodeText location.
// Tags: patchcode, barcode, generation, png, font, manual, csharp, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a Patch Code III barcode, customize its font,
/// position the code text, and save the result as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "PatchCodeIII.png");

        // Create a BarcodeGenerator for Patch Code III with the desired code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch III"))
        {
            // Set manual font mode and specify a 26‑pixel font size.
            generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Pixels = 26f;

            // Make the code text visible by placing it below the barcode symbol.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Patch III barcode saved to: {outputPath}");
    }
}