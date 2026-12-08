// Title: Center-aligned Code128 barcode with auto scaling for narrow receipt printing
// Description: Generates a Code128 barcode with centered human‑readable text, a small X‑dimension, and high resolution, ideal for narrow receipt printers.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to use BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to create printable barcodes. Typical scenarios include receipt, ticket, and label printing where precise text alignment and size control are required. Developers often need to adjust text alignment, scaling, and image resolution to meet device constraints.
// Prompt: Align barcode text to center, enable automatic scaling, and generate image suitable for narrow receipt printing.
// Tags: code128, text-alignment, autosizing, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates creating a centered Code128 barcode image suitable for narrow receipt printing.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting barcode image
        string outputPath = Path.Combine(outputDir, "ReceiptBarcode.png");

        // Sample barcode text that would appear on a receipt
        string codeText = "123456789012";

        // Initialize the barcode generator with Code128 symbology and the sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Center align the human‑readable text beneath the barcode
            generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Center;

            // Disable automatic sizing (use explicit dimensions instead)
            generator.Parameters.AutoSizeMode = AutoSizeMode.None;

            // Set a small X‑dimension (1 pixel) to produce a narrow barcode suitable for receipt printers
            generator.Parameters.Barcode.XDimension.Pixels = 1f;

            // Increase resolution to 300 DPI for sharper print quality
            generator.Parameters.Resolution = 300f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved
        Console.WriteLine($"Barcode image saved to: {outputPath}");
    }
}