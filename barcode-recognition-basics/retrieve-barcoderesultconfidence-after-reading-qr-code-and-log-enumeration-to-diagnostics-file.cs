// Title: Read QR Code and Log Confidence Level
// Description: Generates a QR code, reads it back, extracts the confidence enumeration, and writes the result to a diagnostics log file.
// Category-Description: This example demonstrates Aspose.BarCode generation and recognition APIs. It shows how to create a QR code using BarcodeGenerator, read it with BarCodeReader, and access BarCodeResult.Confidence. Developers working with barcode scanning, quality assessment, or logging diagnostic information commonly use these classes to validate barcode readability and confidence scores.
// Prompt: Retrieve BarCodeResult.Confidence after reading a QR code and log the enumeration to a diagnostics file.
// Tags: qr, barcode, confidence, diagnostics, log, generation, recognition, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a QR code, reading it, and logging the confidence level of detection.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR code image, reads it, and writes confidence information to a log file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the barcode image and log file
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define file paths for the QR code image and diagnostics log
        string barcodePath = Path.Combine(tempDir, "qr.png");
        string logPath = Path.Combine(tempDir, "diagnostics.log");

        // Generate a QR code image and save it as PNG
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Text"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(barcodePath))
        {
            File.AppendAllText(logPath, $"[{DateTime.Now}] Error: Barcode image not found at {barcodePath}{Environment.NewLine}");
            return;
        }

        // Initialize a reader for QR codes and read the generated image
        BaseDecodeType decodeType = DecodeType.QR;
        using (BarCodeReader reader = new BarCodeReader(barcodePath, decodeType))
        {
            BarCodeResult[] results = reader.ReadBarCodes();

            // Handle case where no barcode was detected
            if (results.Length == 0)
            {
                File.AppendAllText(logPath, $"[{DateTime.Now}] No barcode detected.{Environment.NewLine}");
            }
            else
            {
                // Log confidence for each detected QR code
                foreach (BarCodeResult result in results)
                {
                    BarCodeConfidence confidence = result.Confidence;
                    string logEntry = $"[{DateTime.Now}] Detected QR Code. Confidence: {confidence}{Environment.NewLine}";
                    File.AppendAllText(logPath, logEntry);
                }
            }
        }

        // Inform the user where the diagnostics log was written
        Console.WriteLine($"Diagnostics written to: {logPath}");
    }
}