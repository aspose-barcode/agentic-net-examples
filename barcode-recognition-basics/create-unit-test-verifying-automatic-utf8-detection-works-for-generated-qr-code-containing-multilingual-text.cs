// Title: Automatic UTF-8 Detection Test for QR Code with Multilingual Text
// Description: Demonstrates generating a QR code containing Arabic and Japanese characters, then verifies that Aspose.BarCode can automatically detect UTF-8 encoding during recognition.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating QR codes, BarCodeReader for decoding, and the DetectEncoding setting for automatic UTF‑8 detection. Developers working with multilingual data often need to ensure correct encoding handling when scanning barcodes, especially QR codes that may embed Unicode text.
// Prompt: Create a unit test verifying automatic UTF8 detection works for a generated QR code containing multilingual text.
// Tags: qr, utf8, encoding, detection, barcode, generation, recognition, aspose.barcode, unit-test, multilingual

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Generates a QR code with multilingual (Arabic + Japanese) text, then verifies
/// that automatic UTF‑8 detection works correctly during barcode recognition.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs generation, detection with and without
    /// automatic encoding detection, and reports the results.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // Prepare a unique temporary folder and file path for the QR image
        // ------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeUtf8Test_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "qr_utf8.png");

        // ------------------------------------------------------------
        // Define multilingual text (Arabic + Japanese) to encode in the QR code
        // ------------------------------------------------------------
        string originalText = "بالقمة Aspose 常に先を行";

        // ------------------------------------------------------------
        // Generate the QR code using UTF‑8 encoding
        // ------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4; // Set module size
            generator.SetCodeText(originalText, Encoding.UTF8); // Explicitly use UTF‑8
            generator.Save(barcodePath, BarCodeImageFormat.Png); // Save as PNG
        }

        // ------------------------------------------------------------
        // Read the QR code with automatic encoding detection enabled
        // ------------------------------------------------------------
        bool detectionSuccess;
        using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.QR))
        {
            reader.BarcodeSettings.DetectEncoding = true; // Enable auto‑detect
            BarCodeResult[] results = reader.ReadBarCodes();
            detectionSuccess = results.Length > 0 &&
                               !string.IsNullOrEmpty(results[0].CodeText) &&
                               results[0].CodeText.Contains(originalText);
        }

        // ------------------------------------------------------------
        // Read the QR code with automatic encoding detection disabled
        // ------------------------------------------------------------
        bool noDetectionSuccess;
        using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.QR))
        {
            reader.BarcodeSettings.DetectEncoding = false; // Disable auto‑detect
            BarCodeResult[] results = reader.ReadBarCodes();
            noDetectionSuccess = results.Length > 0 &&
                                 !string.IsNullOrEmpty(results[0].CodeText) &&
                                 results[0].CodeText.Contains(originalText);
        }

        // ------------------------------------------------------------
        // Output the test results to the console
        // ------------------------------------------------------------
        Console.WriteLine("Automatic UTF-8 detection test:");
        Console.WriteLine($"DetectEncoding = true  => {(detectionSuccess ? "PASS" : "FAIL")}");
        Console.WriteLine($"DetectEncoding = false => {(noDetectionSuccess ? "FAIL (unexpected)" : "PASS (expected)")}");

        // ------------------------------------------------------------
        // Clean up temporary files and folder
        // ------------------------------------------------------------
        try
        {
            if (File.Exists(barcodePath))
                File.Delete(barcodePath);
            if (Directory.Exists(tempFolder))
                Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore any cleanup errors
        }
    }
}