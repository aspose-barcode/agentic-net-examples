// Title: Barcode resolution comparison between 120 DPI and 300 DPI
// Description: Demonstrates generating a Code128 barcode at two different resolutions (120 DPI and 300 DPI) and compares file size and dimensions to illustrate visual quality impact.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to control image resolution using the BarcodeGenerator.Parameters.Resolution property. Typical use cases include preparing barcodes for print media where DPI influences sharpness and readability. Developers often need to generate barcodes at various DPIs, export them to common image formats, and evaluate size versus quality trade‑offs.
// Prompt: Set barcode resolution to 120 DPI, generate image, and compare visual quality against 300 DPI reference.
// Tags: code128, resolution, image, png, barcode, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates Code128 barcodes at 120 DPI and 300 DPI, saves them as PNG files,
/// and outputs a simple comparison of file size and pixel dimensions.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the demo. Creates temporary files, generates barcodes,
    /// displays comparison data, and leaves the files for optional inspection.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the demo output
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeResolutionDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Barcode content and output file paths
        string codeText = "1234567890";
        string lowResPath = Path.Combine(tempDir, "barcode_120dpi.png");
        string highResPath = Path.Combine(tempDir, "barcode_300dpi.png");

        // Generate a 120 DPI barcode image
        using (var generatorLow = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            generatorLow.Parameters.Resolution = 120f; // Set low resolution
            generatorLow.Save(lowResPath, BarCodeImageFormat.Png);
        }

        // Generate a 300 DPI reference barcode image
        using (var generatorHigh = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            generatorHigh.Parameters.Resolution = 300f; // Set high resolution
            generatorHigh.Save(highResPath, BarCodeImageFormat.Png);
        }

        // Load the generated images to retrieve dimensions and file sizes
        using (var lowBmp = new Bitmap(lowResPath))
        using (var highBmp = new Bitmap(highResPath))
        {
            Console.WriteLine("Low resolution (120 DPI) image:");
            Console.WriteLine($"  Path: {lowResPath}");
            Console.WriteLine($"  Size: {new FileInfo(lowResPath).Length} bytes");
            Console.WriteLine($"  Dimensions: {lowBmp.Width}x{lowBmp.Height} pixels");
            Console.WriteLine();

            Console.WriteLine("High resolution (300 DPI) reference image:");
            Console.WriteLine($"  Path: {highResPath}");
            Console.WriteLine($"  Size: {new FileInfo(highResPath).Length} bytes");
            Console.WriteLine($"  Dimensions: {highBmp.Width}x{highBmp.Height} pixels");
            Console.WriteLine();

            // Calculate and display the dimension ratio between high and low DPI images
            double sizeRatio = (double)highBmp.Width / lowBmp.Width;
            Console.WriteLine($"Dimension ratio (high/low): {sizeRatio:F2}");
            Console.WriteLine("Higher DPI yields larger pixel dimensions, which generally improves visual quality for printing.");
        }

        // Cleanup: optional - keep files for inspection
        // Directory.Delete(tempDir, true);
    }
}