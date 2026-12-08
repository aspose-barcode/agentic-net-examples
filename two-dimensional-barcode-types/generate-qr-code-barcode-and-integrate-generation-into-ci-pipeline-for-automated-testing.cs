// Title: Generate QR Code and validate in CI pipeline
// Description: Demonstrates how to generate a QR Code barcode, save it as PNG, and verify its readability using Aspose.BarCode, suitable for automated CI testing.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows how to use BarcodeGenerator to create QR Code images and BarCodeReader to decode them, a common task for developers implementing automated tests, CI pipelines, or batch processing where barcode validity must be programmatically confirmed. The snippet highlights key API classes such as BarcodeGenerator, BarCodeReader, EncodeTypes, DecodeType, and quality settings.
// Prompt: Generate QR Code barcode and integrate generation into CI pipeline for automated testing.
// Tags: qr code, barcode generation, barcode recognition, ci, automated testing, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates QR Code generation and verification for CI pipelines using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a QR Code, saves it, validates it, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for CI execution
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeCI_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the output image path and the text to encode
        string imagePath = Path.Combine(tempFolder, "qr_code.png");
        string codeText = "Aspose CI QR Test";

        // Generate QR Code using BarcodeGenerator
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Set QR Code specific parameters
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

            // Save the generated barcode as a PNG image
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the QR Code image was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("FAILED: QR code image was not created.");
            return;
        }

        // Read and decode the QR Code using BarCodeReader
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.QR))
        {
            // Optional: set high-performance quality settings for faster decoding
            reader.QualitySettings = QualitySettings.HighPerformance;

            // Perform the decoding operation
            var results = reader.ReadBarCodes();

            // Determine if decoding succeeded
            bool success = results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText);
            Console.WriteLine($"QR Code detection {(success ? "succeeded" : "failed")}.");

            // Output the decoded text when successful
            if (success)
            {
                Console.WriteLine($"Decoded text: {results[0].CodeText}");
            }
        }

        // Clean up temporary files (optional in CI environments)
        try
        {
            File.Delete(imagePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignore cleanup errors in CI environment
        }
    }
}