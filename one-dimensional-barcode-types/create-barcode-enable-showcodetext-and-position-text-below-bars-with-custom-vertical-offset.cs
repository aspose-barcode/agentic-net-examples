// Title: Generate Code128 Barcode with Text Below and Custom Offset
// Description: Demonstrates how to create a Code128 barcode, display the human‑readable code text below the bars, and adjust the vertical spacing.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and CodeTextParameters to produce barcodes for labeling, inventory, and tracking applications. Developers often need to customize the appearance of human‑readable text, such as positioning it below the barcode and setting a specific offset, to meet branding or layout requirements. The snippet serves as a reference for creating barcodes, configuring text display, and exporting images in common formats.
/// Prompt: Create a barcode, enable ShowCodeText, and position text below bars with custom vertical offset.
/// Tags: code128, barcode, showcodetext, textposition, offset, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode, shows the code text below the bars,
/// and applies a custom vertical offset to the text.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary output directory
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define the data to encode and the output file path
        string codeText = "1234567890";
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Create and configure the barcode generator
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Position the human‑readable text below the barcode bars
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Set a custom vertical spacing (offset) of 10 points between bars and text
            generator.Parameters.Barcode.CodeTextParameters.Space.Point = 10f;

            // Save the generated barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine("Barcode generated at: " + outputPath);
    }
}