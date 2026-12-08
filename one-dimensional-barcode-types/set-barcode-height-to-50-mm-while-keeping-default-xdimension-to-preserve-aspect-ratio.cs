// Title: Set barcode height to 50 mm while preserving default XDimension
// Description: Demonstrates how to generate a Code128 barcode image with a specific height of 50 mm, leaving the XDimension at its default value to keep the aspect ratio intact.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to customize barcode dimensions. Typical scenarios include creating barcodes for printing labels or embedding in documents where precise size control is required. Developers often need to adjust height or width while maintaining proportional scaling, and this snippet shows the recommended approach.
// Prompt: Set barcode height to 50 mm while keeping default XDimension to preserve aspect ratio.
// Tags: code128, barcode height, aspect ratio, png output, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a Code128 barcode image with a height of 50 mm, preserving the default XDimension.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates output folder, configures barcode parameters, saves PNG file, and writes the path to console.
    /// </summary>
    static void Main()
    {
        // Determine a temporary directory for the demo output
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full file path for the generated barcode image
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Initialize the barcode generator with Code128 symbology and sample data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the barcode height to 50 mm; XDimension remains default to keep aspect ratio
            generator.Parameters.Barcode.BarHeight.Millimeters = 50f;

            // Save the barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}