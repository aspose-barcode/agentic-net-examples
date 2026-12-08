// Title: Right-aligned Code128 barcode with automatic scaling for narrow label printing
// Description: Generates a Code128 barcode with the text aligned to the right, using a small X‑dimension to suit narrow label printers, and saves it as a PNG image.
// Category-Description: This example demonstrates Aspose.BarCode barcode generation focusing on text alignment, scaling, and image output. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to create a Code128 barcode, adjust text alignment, set X‑dimension for narrow labels, and export to PNG. Developers working on label printing, packaging, or inventory systems often need to control barcode appearance and size, making this a typical use case for Aspose.BarCode.
// Prompt: Align barcode text to right, enable automatic scaling, and generate image for narrow label printing.
// Tags: code128, text-alignment, right-align, scaling, narrow-label, png, aspose.barcode, barcode-generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates aligning barcode text to the right, enabling automatic scaling, and generating a PNG image suitable for narrow label printing.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates and saves a right‑aligned Code128 barcode image.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the temporary directory
        string outputPath = Path.Combine(Path.GetTempPath(), "RightAlignedBarcode.png");
        // Text to encode in the barcode
        string codeText = "1234567890";

        // Initialize the barcode generator with Code128 symbology and the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Align the human‑readable text to the right side of the barcode
            generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Right;

            // Set a small XDimension (module width) to produce a narrow barcode suitable for label printers
            generator.Parameters.Barcode.XDimension.Point = 0.5f;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved
        Console.WriteLine($"Barcode image saved to: {outputPath}");
    }
}