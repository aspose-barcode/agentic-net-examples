// Title: Verify barcode image width in pixels using BarCodeWidth property
// Description: Demonstrates setting the barcode image width in pixels and validates that the generated image matches the expected width.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating how to control barcode dimensions via the Parameters.ImageWidth property and AutoSizeMode. Developers often need to produce barcodes with exact pixel sizes for UI layout or printing, and this snippet shows typical usage of BarcodeGenerator, AutoSizeMode, and image saving.
// Prompt: Design unit test verifying BarCodeWidth set in Pixels yields correct pixel width after generation.
// Tags: barcode, code128, image generation, width, pixels, autosizemode, aspose.barcode, unit-test

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates setting barcode width in pixels and validates the generated image size.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates a barcode, saves it, and checks its pixel width.
    /// </summary>
    static void Main()
    {
        // Expected barcode width in pixels
        const float expectedWidthPixels = 300f;

        // Create a unique temporary directory for test artifacts
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeWidthTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string imagePath = Path.Combine(tempDir, "barcode.png");

        try
        {
            // Initialize barcode generator with Code128 symbology and sample data
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "TEST123"))
            {
                // Enable nearest auto-size mode and set manual image width in pixels
                generator.Parameters.AutoSizeMode = AutoSizeMode.Nearest;
                generator.Parameters.ImageWidth.Pixels = expectedWidthPixels;

                // Generate the barcode bitmap
                using (Bitmap bitmap = generator.GenerateBarCodeImage())
                {
                    // Save the bitmap for optional manual inspection
                    bitmap.Save(imagePath, ImageFormat.Png);

                    // Compare actual bitmap width with expected width (allowing 1px tolerance)
                    int actualWidth = bitmap.Width;
                    int expectedWidth = (int)Math.Round(expectedWidthPixels);
                    if (Math.Abs(actualWidth - expectedWidth) <= 1)
                    {
                        Console.WriteLine($"PASSED: Generated barcode width {actualWidth}px matches expected {expectedWidth}px.");
                    }
                    else
                    {
                        Console.WriteLine($"FAILED: Generated barcode width {actualWidth}px does not match expected {expectedWidth}px.");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors during generation or validation
            Console.WriteLine($"ERROR: Exception occurred - {ex.Message}");
        }
        finally
        {
            // Cleanup temporary files and directory
            try
            {
                if (File.Exists(imagePath))
                {
                    File.Delete(imagePath);
                }
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, true);
                }
            }
            catch
            {
                // Ignored - cleanup failure should not affect test result
            }
        }
    }
}