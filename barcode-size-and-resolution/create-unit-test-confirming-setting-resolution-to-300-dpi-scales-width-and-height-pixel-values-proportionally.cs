// Title: Barcode resolution scaling verification example
// Description: Demonstrates how changing the barcode generator resolution affects the pixel dimensions of the resulting image, confirming proportional scaling.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, its Parameters (including Resolution and XDimension), and image handling via Aspose.Drawing.Bitmap. Typical use cases involve generating barcodes at different DPI settings for print or screen rendering, where developers need to ensure that image size scales predictably with resolution.
// Prompt: Create unit test confirming setting resolution to 300 dpi scales width and height pixel values proportionally.
// Tags: barcode, datamatrix, resolution, scaling, aspose.barcode, image-generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates resolution scaling for DataMatrix barcodes using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a DataMatrix barcode image at the specified resolution.
    /// </summary>
    /// <param name="codeText">The text to encode in the barcode.</param>
    /// <param name="resolution">The desired image resolution in DPI.</param>
    /// <returns>A <see cref="Bitmap"/> containing the generated barcode.</returns>
    static Bitmap GenerateBarcode(string codeText, float resolution)
    {
        // Initialize the barcode generator for DataMatrix symbology.
        var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, codeText);
        // Set the module size (X dimension) to 1 millimeter.
        generator.Parameters.Barcode.XDimension.Millimeters = 1f;
        // Apply the requested resolution.
        generator.Parameters.Resolution = resolution;
        // Generate and return the barcode image.
        return generator.GenerateBarCodeImage();
    }

    /// <summary>
    /// Entry point that generates barcodes at two resolutions and verifies proportional scaling.
    /// </summary>
    static void Main()
    {
        const string code = "Test123";
        const float lowRes = 96f;   // Baseline resolution (dpi)
        const float highRes = 300f; // Target high resolution (dpi)

        // Generate barcode images at low and high resolutions.
        using (Bitmap lowBitmap = GenerateBarcode(code, lowRes))
        using (Bitmap highBitmap = GenerateBarcode(code, highRes))
        {
            // Capture dimensions of the low‑resolution image.
            int lowWidth = lowBitmap.Width;
            int lowHeight = lowBitmap.Height;

            // Capture dimensions of the high‑resolution image.
            int highWidth = highBitmap.Width;
            int highHeight = highBitmap.Height;

            // Compute expected high‑resolution dimensions based on proportional scaling.
            int expectedHighWidth = (int)Math.Round(lowWidth * highRes / lowRes);
            int expectedHighHeight = (int)Math.Round(lowHeight * highRes / lowRes);

            // Allow a tolerance of ±1 pixel due to rounding.
            bool widthMatches = Math.Abs(highWidth - expectedHighWidth) <= 1;
            bool heightMatches = Math.Abs(highHeight - expectedHighHeight) <= 1;

            if (widthMatches && heightMatches)
            {
                Console.WriteLine("PASSED: Resolution scaling is proportional.");
                Console.WriteLine($"LowRes ({lowRes} dpi) size: {lowWidth}x{lowHeight}");
                Console.WriteLine($"HighRes ({highRes} dpi) size: {highWidth}x{highHeight}");
                Console.WriteLine($"Expected HighRes size: {expectedHighWidth}x{expectedHighHeight}");
            }
            else
            {
                Console.WriteLine("FAILED: Resolution scaling is not proportional.");
                Console.WriteLine($"LowRes ({lowRes} dpi) size: {lowWidth}x{lowHeight}");
                Console.WriteLine($"HighRes ({highRes} dpi) size: {highWidth}x{highHeight}");
                Console.WriteLine($"Expected HighRes size: {expectedHighWidth}x{expectedHighHeight}");
            }
        }
    }
}