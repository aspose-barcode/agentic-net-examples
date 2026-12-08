// Title: Generate MaxiCode barcode with custom quiet zone
// Description: Demonstrates how to create a MaxiCode barcode and adjust its quiet zone (padding) to meet specific scanning requirements.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and barcode parameter settings such as XDimension and Padding. Typical use cases include creating high‑density 2‑D barcodes for logistics, where precise quiet zone dimensions are required for reliable scanner performance. Developers often need to customize module size and padding to comply with industry standards.
// Prompt: Generate a MaxiCode barcode with a custom quiet zone size to meet specific scanning requirements.
// Tags: maxicode, quiet zone, barcode generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a MaxiCode barcode with a custom quiet zone.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, saves it as PNG, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Define output directory and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "MaxiCodeExample");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the generated PNG file
        string outputPath = Path.Combine(outputDir, "maxicode.png");

        // Create a MaxiCode barcode generator with sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, "Sample MaxiCode Data"))
        {
            // Set module (pixel) size for the barcode
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            // Customize quiet zone by setting padding on all sides (in points)
            generator.Parameters.Barcode.Padding.Left.Point = 20f;
            generator.Parameters.Barcode.Padding.Top.Point = 20f;
            generator.Parameters.Barcode.Padding.Right.Point = 20f;
            generator.Parameters.Barcode.Padding.Bottom.Point = 20f;

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"MaxiCode barcode generated at: {outputPath}");
    }
}