// Title: Set barcode text font to Times New Roman italic 16 pt
// Description: Demonstrates how to configure the barcode text font using Aspose.BarCode, applying Times New Roman italic style at 16 pt for emphasis.
// Category-Description: This example belongs to the Aspose.BarCode text formatting category, showing how to use BarcodeGenerator, EncodeTypes, and CodeTextParameters to customize barcode captions. Typical use cases include branding, readability enhancements, and meeting design guidelines. Developers often need to adjust font family, style, and size when generating barcodes for print or digital media.
// Prompt: Set barcode text font to Times New Roman, italic style, size 16 pt for emphasis.
// Tags: code128, font, png, barcodegenerator, codetextparameters

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates a Code128 barcode with custom text font settings and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output directory, configures the barcode generator,
    /// applies font customizations, saves the image, and writes the result path to the console.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary output directory for the generated barcode image
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define the full file path for the PNG output
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Initialize the barcode generator with Code128 symbology and sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Switch to manual font mode so explicit font settings are respected
            generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;

            // Apply the desired font: Times New Roman, italic style, 16 pt size
            generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "Times New Roman";
            generator.Parameters.Barcode.CodeTextParameters.Font.Style = FontStyle.Italic;
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 16f;

            // Save the configured barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}