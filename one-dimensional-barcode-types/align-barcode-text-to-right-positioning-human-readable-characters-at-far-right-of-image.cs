// Title: Right-aligned barcode text example
// Description: Demonstrates how to align human‑readable text to the right side of a barcode image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and CodeTextParameters to control text alignment and placement. Developers often need to position human‑readable characters relative to the barcode for better visual integration in labels, packaging, or UI displays. The snippet shows typical steps: creating a generator, setting alignment and location, and saving the image.
// Prompt: Align barcode text to the right, positioning human‑readable characters at the far right of the image.
// Tags: barcode, code128, text alignment, right align, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates right alignment of barcode text using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a Code128 barcode with right‑aligned text and saves it as PNG.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the output image
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeRightAlign_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define the full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "right_aligned.png");

        // The data to encode in the barcode
        string codeText = "1234567890";

        // Initialize the barcode generator with Code128 symbology and the specified text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Align the human‑readable text to the right side of the barcode
            generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Right;

            // Position the text below the barcode bars
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine("Barcode saved to: " + outputPath);
    }
}