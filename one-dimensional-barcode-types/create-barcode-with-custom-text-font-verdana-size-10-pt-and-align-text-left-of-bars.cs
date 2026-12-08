// Title: Generate Code128 barcode with Verdana font and left-aligned text
// Description: Demonstrates creating a Code128 barcode, setting the code text font to Verdana 10 pt, and aligning the text to the left of the bars.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to customize code text appearance using the BarcodeGenerator, CodeTextParameters, and related classes. Typical use cases include branding, readability adjustments, and layout control for printed labels. Developers often need to modify font, size, alignment, and position of the human‑readable text alongside the barcode.
// Prompt: Create a barcode with custom text font Verdana, size 10 pt, and align text left of the bars.
// Tags: code128, barcode generation, custom font, text alignment, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a barcode with custom text font and alignment using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Creates the barcode image and saves it to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Define output directory in the system temporary folder
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG image
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Initialize the generator for Code128 symbology with sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Enable manual font mode to apply a custom font size
            generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;

            // Set the desired font family and size (Verdana, 10 pt)
            generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "Verdana";
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 10f;

            // Align the human‑readable text to the left of the barcode bars
            generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Left;

            // Position the text below the barcode (default setting)
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved
        Console.WriteLine("Barcode image saved to: " + outputPath);
    }
}