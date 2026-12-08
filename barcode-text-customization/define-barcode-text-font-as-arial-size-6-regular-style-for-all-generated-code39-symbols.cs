// Title: Code39 barcode generation with custom Arial font
// Description: Demonstrates generating Code39 barcodes with the text rendered in Arial, size 6, regular style, and saving them as PNG files.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to customize the code text appearance using the FontMode and Font properties of the CodeTextParameters class. Typical use cases include creating machine‑readable labels with specific font requirements for branding or compliance. Developers often need to set font family, size, and style when generating barcodes programmatically.
// Prompt: Define barcode text font as Arial, size 6, regular style for all generated Code39 symbols.
// Tags: code39, barcode, font, arial, size6, regular, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates Code39 barcodes with custom font settings and saves them as PNG images.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates sample barcodes with Arial font, size 6, regular style.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for output files.
        string outputDir = Path.Combine(Path.GetTempPath(), "Code39Demo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Sample texts to encode as Code39 barcodes.
        string[] samples = { "CODE39", "12345", "ABC-XYZ" };

        // Iterate over each sample text and generate a barcode.
        foreach (string text in samples)
        {
            // Initialize the barcode generator for Code39 symbology with the current text.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code39, text))
            {
                // Switch to manual font mode to apply custom font settings.
                generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;
                // Set the font family to Arial.
                generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "Arial";
                // Set the font size to 6 points.
                generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 6f;
                // Use regular (non‑bold, non‑italic) style.
                generator.Parameters.Barcode.CodeTextParameters.Font.Style = FontStyle.Regular;

                // Build the full file path for the PNG image.
                string filePath = Path.Combine(outputDir, $"{text}.png");
                // Save the generated barcode image in PNG format.
                generator.Save(filePath, BarCodeImageFormat.Png);
                // Output the location of the saved file.
                Console.WriteLine($"Saved barcode for \"{text}\" to {filePath}");
            }
        }

        // Indicate that all barcodes have been generated.
        Console.WriteLine("Barcode generation completed.");
    }
}