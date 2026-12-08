// Title: Enable tryHarder mode with BarCodeReader for low‑contrast QR codes
// Description: Demonstrates configuring Aspose.BarCode's BarCodeReader quality settings to improve detection of low‑contrast barcodes, such as QR codes captured under challenging lighting.
// Category-Description: This example belongs to the Aspose.BarCode reading category, showcasing how to adjust QualitySettings (ComplexBackgroundMode, BarcodeQualityMode, DeconvolutionMode) to emulate tryHarder behavior. Developers working with barcode recognition in adverse conditions—low contrast, noisy backgrounds, or poor lighting—can use these settings to increase detection reliability. Typical use cases include inventory scanning in warehouses, mobile capture in dim environments, and automated inspection systems.
// Prompt: Configure BarCodeReader to enable tryHarder mode for detecting low‑contrast barcodes in challenging lighting.
// Tags: barcode, qr, low-contrast, tryharder, reading, qualitysettings, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a QR barcode and reads it using
/// <see cref="BarCodeReader"/> with quality settings that emulate the tryHarder mode,
/// useful for low‑contrast barcode detection.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a sample QR barcode, configures the reader with
    /// enhanced quality settings, reads the barcode, and outputs the result.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcode_TryHarder_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Path for the generated barcode image
        string barcodePath = Path.Combine(tempFolder, "sample_qr.png");

        // Generate a simple QR barcode and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "LowContrastTest"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify the file exists before attempting to read
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read the barcode with enhanced settings (try‑harder equivalent)
        using (var reader = new BarCodeReader(barcodePath, DecodeType.QR))
        {
            // Enable settings that improve detection of low‑contrast or difficult barcodes
            reader.QualitySettings.ComplexBackground = ComplexBackgroundMode.Enabled;
            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low;
            reader.QualitySettings.Deconvolution = DeconvolutionMode.Slow;
            reader.QualitySettings.AllowIncorrectBarcodes = true; // tolerate minor errors

            // Perform recognition
            BarCodeResult[] results = reader.ReadBarCodes();

            Console.WriteLine($"Barcodes read: {results.Length}");
            foreach (BarCodeResult result in results)
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                Console.WriteLine($"Reading quality: {result.ReadingQuality}");
            }
        }

        // Clean up temporary files
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored – cleanup failure should not affect program exit
        }
    }
}