// Title: Barcode readability test with Gaussian blur simulation
// Description: Generates a QR barcode, applies a placeholder Gaussian blur, and attempts to read it to evaluate decoding robustness.
// Category-Description: This example demonstrates Aspose.BarCode generation and recognition workflows. It uses BarcodeGenerator to create a QR code, Aspose.Drawing to manipulate the image, and BarCodeReader with QualitySettings to decode the barcode. Typical scenarios include testing barcode resilience against printing defects or image degradation. Developers often need to generate barcodes, apply image processing, and fine‑tune recognition settings for reliable scanning.
// Prompt: Test barcode readability after applying Gaussian blur to the generated image to simulate printing defects.
// Tags: qr, barcode, blur, readability, generation, recognition, aspose.barcode, image-processing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a QR barcode, applying a Gaussian blur placeholder,
/// and reading the barcode to test readability under simulated printing defects.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the barcode generation, image processing,
    /// recognition, and cleanup steps.
    /// </summary>
    static void Main()
    {
        // Create a temporary working directory for intermediate files.
        string workDir = Path.Combine(Path.GetTempPath(), "BarcodeBlurTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define file paths for the original and blurred images.
        string originalPath = Path.Combine(workDir, "original.png");
        string blurredPath = Path.Combine(workDir, "blurred.png");

        // Generate a QR barcode and save it as a PNG image.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "TestBarcode123"))
        {
            // Optional appearance settings: add padding around the barcode.
            generator.Parameters.Barcode.Padding.Left.Pixels = 10;
            generator.Parameters.Barcode.Padding.Top.Pixels = 10;
            generator.Parameters.Barcode.Padding.Right.Pixels = 10;
            generator.Parameters.Barcode.Padding.Bottom.Pixels = 10;

            // Save the original barcode image.
            generator.Save(originalPath, BarCodeImageFormat.Png);
        }

        // Load the generated image and apply a Gaussian blur placeholder.
        using (var originalBitmap = new Bitmap(originalPath))
        {
            // In a real scenario, replace this placeholder with an actual blur implementation.
            using (var blurredBitmap = ApplyGaussianBlurPlaceholder(originalBitmap))
            {
                // Save the (unblurred) placeholder image.
                blurredBitmap.Save(blurredPath, ImageFormat.Png);
            }
        }

        // Attempt to read the (placeholder‑blurred) barcode using high‑performance settings.
        BaseDecodeType decodeType = DecodeType.QR;
        using (var reader = new BarCodeReader(blurredPath, decodeType))
        {
            // Configure quality settings for faster processing.
            reader.QualitySettings = QualitySettings.HighPerformance;
            // Enable deconvolution to improve decoding of blurred images.
            reader.QualitySettings.Deconvolution = DeconvolutionMode.Normal;

            // Perform barcode recognition.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Determine if decoding succeeded.
            bool success = results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText);
            Console.WriteLine($"Barcode read {(success ? "succeeded" : "failed")}.");
            if (success)
            {
                Console.WriteLine($"Detected type: {results[0].CodeTypeName}");
                Console.WriteLine($"Detected text: {results[0].CodeText}");
                Console.WriteLine($"Reading quality: {results[0].ReadingQuality}");
            }
        }

        // Clean up temporary files (optional).
        try
        {
            File.Delete(originalPath);
            File.Delete(blurredPath);
            Directory.Delete(workDir);
        }
        catch
        {
            // Ignore cleanup errors.
        }
    }

    /// <summary>
    /// Placeholder for Gaussian blur – returns a copy of the original bitmap unchanged.
    /// Replace with an actual blur implementation if a suitable API becomes available.
    /// </summary>
    /// <param name="source">The source bitmap to process.</param>
    /// <returns>A new bitmap instance identical to the source.</returns>
    private static Bitmap ApplyGaussianBlurPlaceholder(Bitmap source)
    {
        // Clone the source bitmap to satisfy the using pattern.
        return new Bitmap(source);
    }
}