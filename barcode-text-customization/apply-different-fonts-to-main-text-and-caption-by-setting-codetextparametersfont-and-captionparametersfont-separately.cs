// Title: Apply distinct fonts to barcode text and caption
// Description: Demonstrates how to set separate fonts for the main PDF417 barcode text and an above caption using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing font customization via CodeTextParameters.Font and CaptionParameters.Font. Developers often need to style barcode text and accompanying captions for branding or readability, using classes like BarcodeGenerator, CodeTextParameters, and CaptionParameters.
// Prompt: Apply different fonts to main text and caption by setting CodetextParameters.Font and CaptionParameters.Font separately.
// Tags: pdf417, font, caption, png, barcodegenerator, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates a PDF417 barcode with customized fonts for the barcode text and an above caption,
/// then saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, configures barcode fonts,
    /// generates the barcode, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine and ensure the output directory exists
        string outputDir = Path.Combine(Environment.CurrentDirectory, "Output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the generated barcode image
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Initialize the barcode generator for PDF417 with sample code text
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample123"))
        {
            // Configure the main barcode text font (Helvetica, 14pt, bold)
            generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "Helvetica";
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 14f;
            generator.Parameters.Barcode.CodeTextParameters.Font.Style = FontStyle.Bold;

            // Enable and configure the caption placed above the barcode
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Top Caption";
            generator.Parameters.CaptionAbove.Font.FamilyName = "Courier New";
            generator.Parameters.CaptionAbove.Font.Size.Point = 10f;
            generator.Parameters.CaptionAbove.Font.Style = FontStyle.Italic;

            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}