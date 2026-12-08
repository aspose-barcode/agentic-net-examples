// Title: Generate QR Code with custom two‑module margin
// Description: This example creates a QR Code barcode, sets a margin equal to two modules for visual padding, and saves it as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation focusing on QR Code symbology and layout customization. It uses the BarcodeGenerator class and its Parameters to adjust XDimension and Padding, a common requirement when integrating barcodes into documents or UI where whitespace control is needed. Suitable for developers needing to produce QR codes with precise visual spacing.
// Prompt: Generate QR Code barcode and set margin to two modules for visual padding.
// Tags: qr code, barcode generation, margin, padding, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR Code barcode with a margin of two modules and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the QR Code, applies padding, and writes the image to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Define output folder and file path
        string outputFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputFolder);
        string outputPath = Path.Combine(outputFolder, "QrCodeWithMargin.png");

        // Initialize QR Code generator with sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Code"))
        {
            // Set module size (XDimension) to 2 points
            generator.Parameters.Barcode.XDimension.Point = 2f;

            // Calculate margin equal to two modules (2 * XDimension)
            float margin = generator.Parameters.Barcode.XDimension.Point * 2f;

            // Apply equal padding on all sides
            generator.Parameters.Barcode.Padding.Left.Point = margin;
            generator.Parameters.Barcode.Padding.Top.Point = margin;
            generator.Parameters.Barcode.Padding.Right.Point = margin;
            generator.Parameters.Barcode.Padding.Bottom.Point = margin;

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"QR Code saved to: {outputPath}");
    }
}