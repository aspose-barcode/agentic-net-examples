// Title: QR Code Generation with Binary Mode Error Handling and Fallback
// Description: Demonstrates generating a QR code in Binary encode mode, handling errors caused by non‑ASCII text, and falling back to Auto mode.
// Category-Description: This example belongs to the Aspose.BarCode QR code generation category. It showcases the use of BarcodeGenerator, EncodeTypes.QR, and QREncodeMode to create QR symbols. Developers often need to switch encoding modes based on data content; this snippet illustrates typical error handling when Binary mode cannot represent Unicode characters and provides a fallback strategy, useful for robust barcode creation pipelines.
// Prompt: Implement error handling for unsupported encoding mode when Binary mode receives non‑ASCII text.
// Tags: qr code, binary mode, error handling, fallback, aspose.barcode, generation, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR code using Binary mode, catches encoding errors for Unicode text,
/// and falls back to Auto mode if necessary.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates QR codes with error handling for unsupported encoding modes.
    /// </summary>
    static void Main()
    {
        // Prepare temporary output file paths
        string tempDir = Path.GetTempPath();
        string binaryPath = Path.Combine(tempDir, "qr_binary.png");
        string fallbackPath = Path.Combine(tempDir, "qr_fallback.png");

        // Unicode text that cannot be encoded in Binary mode (non‑ASCII characters)
        string unicodeText = "こんにちは"; // Japanese greeting

        // Create a BarcodeGenerator for QR code generation
        using (var generator = new BarcodeGenerator(EncodeTypes.QR))
        {
            // Set the code text and request Binary encoding mode
            generator.CodeText = unicodeText;
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Binary;

            try
            {
                // Attempt to save the QR code in Binary mode
                generator.Save(binaryPath, BarCodeImageFormat.Png);
                Console.WriteLine($"QR code saved in Binary mode: {binaryPath}");
            }
            catch (Exception ex)
            {
                // Binary mode failed (likely due to unsupported characters)
                Console.WriteLine($"Error generating QR in Binary mode: {ex.Message}");

                // Switch to Auto mode as a fallback
                generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Auto;
                try
                {
                    // Attempt to save the QR code using Auto mode
                    generator.Save(fallbackPath, BarCodeImageFormat.Png);
                    Console.WriteLine($"QR code saved with fallback Auto mode: {fallbackPath}");
                }
                catch (Exception fallbackEx)
                {
                    // Fallback generation also failed
                    Console.WriteLine($"Fallback generation failed: {fallbackEx.Message}");
                }
            }
        }
    }
}