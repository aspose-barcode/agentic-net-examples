// Title: Center barcode text and enable auto‑scaling for narrow widths
// Description: Demonstrates how to center the human‑readable text of a Code128 barcode and automatically scale it to fit a reduced image width.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and related parameter classes to control text alignment, auto‑size mode, and image dimensions. Developers creating compact barcodes for labels, receipts, or mobile screens often need to center text and ensure the barcode scales correctly without manual size calculations.
// Prompt: Align barcode text to center and enable automatic scaling to fit within narrow barcode width.
// Tags: code128, text-alignment, autosizing, png, barcodegenerator, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates a Code128 barcode with centered text and automatic scaling to fit a narrow image width.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures alignment and scaling, and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the barcode content.
        string codeText = "ABC123";

        // Build the output file path in the system temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "centered_scaled.png");

        // Ensure the target directory exists before saving.
        string outputDir = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Initialize the barcode generator with Code128 symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Center the human‑readable text beneath the barcode.
            generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Center;

            // Enable automatic scaling to fit the specified narrow width.
            generator.Parameters.AutoSizeMode = AutoSizeMode.Nearest;
            generator.Parameters.ImageWidth.Pixels = 200f; // Desired narrow width in pixels.

            // Optionally adjust the module (X) dimension for visual clarity.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode image as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}