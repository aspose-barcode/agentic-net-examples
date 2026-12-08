// Title: Validate ReadingQuality based on barcode image resolution
// Description: Demonstrates generating low‑ and high‑resolution QR barcodes, reading their ReadingQuality, and verifying that a quality of 100 is achieved only when the image meets a defined resolution threshold.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the BarcodeGenerator class for creating barcodes with specific DPI settings and the BarCodeReader class for extracting barcode data, including the ReadingQuality metric. Developers often need to assess image quality to ensure reliable scanning; this snippet illustrates how to programmatically validate that a barcode image meets a minimum resolution before it can achieve perfect reading quality.
// Prompt: Validate that ReadingQuality reaches 100 only when the barcode image meets a minimum resolution threshold.
// Tags: qr, readingquality, resolution, barcode, generation, recognition, quality-assessment, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates QR barcodes at different resolutions,
/// reads their <c>ReadingQuality</c>, and checks the relationship between
/// image DPI and a perfect quality score (100).
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates temporary barcode images, evaluates their quality,
    /// prints results, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        const float resolutionThreshold = 200f; // Minimum DPI required for perfect quality
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeQuality_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir); // Ensure the working folder exists

        string lowResPath = Path.Combine(tempDir, "low.png");
        string highResPath = Path.Combine(tempDir, "high.png");

        // Generate low‑resolution barcode (96 DPI)
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "TestLow"))
        {
            generator.Parameters.Resolution = 96f;
            generator.Save(lowResPath, BarCodeImageFormat.Png);
        }

        // Generate high‑resolution barcode (300 DPI)
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "TestHigh"))
        {
            generator.Parameters.Resolution = 300f;
            generator.Save(highResPath, BarCodeImageFormat.Png);
        }

        // Read the quality metric from each image
        double lowQuality = ReadReadingQuality(lowResPath);
        double highQuality = ReadReadingQuality(highResPath);

        // Output the results with inferred DPI values
        Console.WriteLine($"Low resolution ({generatorResolution(lowResPath)} dpi) ReadingQuality: {lowQuality}");
        Console.WriteLine($"High resolution ({generatorResolution(highResPath)} dpi) ReadingQuality: {highQuality}");

        // Validate low‑resolution image quality
        if (lowQuality == 100 && generatorResolution(lowResPath) >= resolutionThreshold)
        {
            Console.WriteLine("Unexpected: Low resolution image reached ReadingQuality 100.");
        }
        else if (lowQuality < 100 && generatorResolution(lowResPath) < resolutionThreshold)
        {
            Console.WriteLine("Correct: Low resolution image did not reach ReadingQuality 100.");
        }

        // Validate high‑resolution image quality
        if (highQuality == 100 && generatorResolution(highResPath) >= resolutionThreshold)
        {
            Console.WriteLine("Correct: High resolution image reached ReadingQuality 100.");
        }
        else if (highQuality < 100 && generatorResolution(highResPath) >= resolutionThreshold)
        {
            Console.WriteLine("Unexpected: High resolution image did not reach ReadingQuality 100.");
        }

        // Cleanup temporary files and directory
        try
        {
            if (File.Exists(lowResPath)) File.Delete(lowResPath);
            if (File.Exists(highResPath)) File.Delete(highResPath);
            Directory.Delete(tempDir, true);
        }
        catch
        {
            // Ignore cleanup errors to avoid breaking the flow
        }
    }

    /// <summary>
    /// Reads the <c>ReadingQuality</c> value from the first detected QR code in the specified image.
    /// </summary>
    /// <param name="imagePath">Full path to the barcode image.</param>
    /// <returns>The reading quality as a double, or <c>double.NaN</c> if the file is missing or no barcode is found.</returns>
    static double ReadReadingQuality(string imagePath)
    {
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return double.NaN;
        }

        using (var reader = new BarCodeReader(imagePath, DecodeType.QR))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                return result.ReadingQuality; // Return the first result's quality
            }
        }

        Console.WriteLine($"No barcode detected in: {imagePath}");
        return double.NaN;
    }

    /// <summary>
    /// Retrieves the DPI used during generation based on the known file naming convention.
    /// </summary>
    /// <param name="imagePath">Full path to the generated barcode image.</param>
    /// <returns>The DPI value that was set when the image was created.</returns>
    static float generatorResolution(string imagePath)
    {
        // Simple heuristic: infer resolution from file name suffix used during generation
        if (imagePath.Contains("low.png")) return 96f;
        if (imagePath.Contains("high.png")) return 300f;
        return 0f;
    }
}