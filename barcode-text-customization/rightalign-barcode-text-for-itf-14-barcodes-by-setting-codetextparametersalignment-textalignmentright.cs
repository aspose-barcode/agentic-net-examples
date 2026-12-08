// Title: Right-align text for ITF‑14 barcode
// Description: Demonstrates how to generate an ITF‑14 barcode with the human‑readable text aligned to the right side of the barcode.
// Category-Description: Shows a basic Aspose.BarCode generation scenario for the ITF‑14 symbology. The example uses BarcodeGenerator, EncodeTypes, and CodetextParameters to customize text alignment, a common requirement when integrating barcodes into packaging labels. Developers looking for barcode rendering, dimension tuning, and text positioning can refer to this snippet.
// Prompt: Right-align barcode text for ITF‑14 barcodes by setting CodetextParameters.Alignment = TextAlignment.Right.
// Tags: itf-14, barcode, text-alignment, right-align, aspose.barcode, png, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates an ITF‑14 barcode image with the codetext aligned to the right.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary folder, configures the barcode generator,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define a temporary output directory and ensure it exists.
        string outputDir = Path.Combine(Path.GetTempPath(), "ITF14Demo");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG file.
        string outPath = Path.Combine(outputDir, "ITF14_RightAligned.png");

        // Initialize the barcode generator for ITF‑14 with sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
        {
            // Set the X‑dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Align the human‑readable text to the right side of the barcode.
            generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Right;

            // Save the barcode image as PNG.
            generator.Save(outPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outPath}");
    }
}