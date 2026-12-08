// Title: Generate Code128 Barcode with Custom Font and Centered Text
// Description: Demonstrates setting the human‑readable text of a Code128 barcode to Comic Sans MS, 11 pt, aligning it centrally, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to customize barcode appearance using the BarcodeGenerator, EncodeTypes, and CodeTextParameters classes. Typical scenarios include creating decorative labels, product tags, or any printed media where styled text is required alongside the barcode. Developers often need to adjust font, size, and alignment to match branding guidelines or design specifications.
// Prompt: Set barcode text font to Comic Sans MS, size 11 pt, and align text centrally for decorative labels.
// Tags: barcode symbology, text formatting, image output, aspose.barcode, code128, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with custom text styling and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a temporary output folder, configures barcode appearance,
    /// generates the barcode image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the generated barcode image
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define the full file path for the PNG output
        string outputPath = Path.Combine(outputDir, "decorative_label.png");

        // Initialize the barcode generator with Code128 symbology and sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "SampleLabel"))
        {
            // Configure the human‑readable text font to Comic Sans MS, 11 pt
            generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;
            generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "Comic Sans MS";
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 11f;

            // Align the text centrally beneath the barcode
            generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Center;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the generated barcode image
        Console.WriteLine("Barcode generated at: " + outputPath);
    }
}