// Title: Verify UTF-8 QR barcode decoding consistency between automatic and manual methods
// Description: Demonstrates how to generate a QR code with UTF-8 text, then reads it using Aspose.BarCode with automatic encoding detection and manual UTF-8 decoding, confirming both produce the same result.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator, BarCodeReader, and encoding settings (DetectEncoding) for QR codes. Developers often need to ensure that automatic encoding detection matches explicit UTF-8 decoding when handling multilingual data, making this pattern useful for unit testing and validation scenarios.
// Prompt: Write a unit test confirming manual decoding using Encoding.UTF8 produces identical results to automatic detection for UTF8 barcodes.
// Tags: qr, utf-8, encoding, barcode, generation, recognition, unit-test, aspose.barcode

using System;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a QR code containing UTF‑8 text and verifies that
/// automatic encoding detection yields the same result as manual UTF‑8 decoding.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR code, reads it with two different
    /// encoding settings, and prints the test outcome.
    /// </summary>
    static void Main()
    {
        // Text containing Japanese characters; will be encoded as UTF‑8.
        string originalText = "Aspose常に先を行";

        // Create a QR code generator with default settings.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR))
        {
            // Set module size to 8 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 8;

            // Use automatic QR encoding mode.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Auto;

            // Assign the text to the barcode using UTF‑8 encoding.
            generator.SetCodeText(originalText, Encoding.UTF8);

            // Generate the barcode image in memory.
            using (var bitmap = generator.GenerateBarCodeImage())
            {
                // ---------- Automatic encoding detection ----------
                string autoDecoded = null;
                using (var readerAuto = new BarCodeReader(bitmap, DecodeType.QR))
                {
                    // Enable automatic detection of the text encoding.
                    readerAuto.BarcodeSettings.DetectEncoding = true;

                    // Read the first barcode found.
                    foreach (var result in readerAuto.ReadBarCodes())
                    {
                        autoDecoded = result.CodeText;
                        break;
                    }
                }

                // ---------- Manual UTF‑8 decoding ----------
                string manualDecoded = null;
                using (var readerManual = new BarCodeReader(bitmap, DecodeType.QR))
                {
                    // Disable automatic detection; we'll decode manually.
                    readerManual.BarcodeSettings.DetectEncoding = false;

                    // Read the first barcode and extract text using UTF‑8.
                    foreach (var result in readerManual.ReadBarCodes())
                    {
                        manualDecoded = result.GetCodeText(Encoding.UTF8);
                        break;
                    }
                }

                // Verify that both decoding approaches produce identical results.
                bool testPassed = autoDecoded != null && manualDecoded != null && autoDecoded == manualDecoded;

                // Output the test result and decoded values.
                Console.WriteLine(testPassed ? "Test Passed" : "Test Failed");
                Console.WriteLine($"Auto Decoded: {autoDecoded}");
                Console.WriteLine($"Manual Decoded: {manualDecoded}");
            }
        }
    }
}