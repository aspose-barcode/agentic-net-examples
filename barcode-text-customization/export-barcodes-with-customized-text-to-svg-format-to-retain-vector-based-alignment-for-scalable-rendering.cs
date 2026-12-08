// Title: Export Code39 barcode with custom text to SVG
// Description: Demonstrates generating a Code39 barcode, customizing its human‑readable text, and saving it as an SVG file for scalable vector rendering.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to create barcodes with tailored appearance. Developers often need to produce vector‑based barcodes for web or print, adjust text placement, font, and alignment, and export to formats like SVG. The snippet serves as a reference for common barcode creation tasks in .NET applications.
// Prompt: Export barcodes with customized text to SVG format to retain vector‑based alignment for scalable rendering.
// Tags: code39, barcode, svg, custom text, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates exporting a Code39 barcode with customized human‑readable text to an SVG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, applies text formatting, and saves the result as SVG.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeSvgDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting SVG file
        string outputPath = Path.Combine(outputDir, "custom_text_barcode.svg");

        // Initialize the barcode generator with Code39 symbology and the data to encode
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "12345"))
        {
            // Customize the appearance of the human‑readable text
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;          // Place text below the barcode
            generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Center;    // Center align the text
            generator.Parameters.Barcode.CodeTextParameters.Space.Point = 5f;                     // Set spacing between barcode and text
            generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "Helvetica";       // Choose font family
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 14f;               // Set font size

            // Attempt to save the barcode as an SVG file (vector format)
            try
            {
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to save SVG: {ex.Message}");
            }
        }
    }
}