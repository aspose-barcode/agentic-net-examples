// Title: Generate Code128 barcode with custom font and save as PNG
// Description: This example creates a Code128 barcode from a payload, applies a manual Lucida Handwriting underline font of 10 pt to the code text, positions the text below the bars, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation with text formatting. Shows how to use BarcodeGenerator, set CodeTextParameters (font mode, family, style, size, location) to customize the human‑readable text. Useful for developers needing to produce barcodes with specific font styling for labels, packaging, or documentation.
// Prompt: Generate a Code128 barcode from supplied payload data, set text font to Lucida Handwriting, underline, 10 pt in FontMode.Manual, then save PNG. Keep CodeText visible below the bars.
// Tags: code128, barcode, font, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with customized code‑text appearance
/// and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, applies font settings, and writes the image to disk.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument can be the payload string.</param>
    static void Main(string[] args)
    {
        // Determine the payload to encode; use default if none provided.
        string payload = args.Length > 0 ? args[0] : "1234567890";

        // Build the full output path for the PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Initialize the barcode generator for Code128 with the specified payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Configure the code‑text appearance.
            generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;                     // Use manual font settings.
            generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "Lucida Handwriting";       // Set font family.
            generator.Parameters.Barcode.CodeTextParameters.Font.Style = FontStyle.Underline;            // Apply underline style.
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 10f;                       // Set font size to 10 pt.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;               // Position text below the bars.

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}