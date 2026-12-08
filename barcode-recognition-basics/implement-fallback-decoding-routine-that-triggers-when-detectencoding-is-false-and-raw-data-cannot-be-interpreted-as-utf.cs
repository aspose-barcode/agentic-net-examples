// Title: QR Code Generation and Decoding with Custom Encoding and Fallback
// Description: Demonstrates generating a QR code using Windows-1253 encoding, reading it with DetectEncoding disabled, and applying a fallback decoding routine when UTF-8 conversion fails.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for scanning, and handling raw byte data when automatic encoding detection is turned off. Developers often need to control encoding explicitly for non‑UTF8 data or implement custom fallback logic, making this pattern useful for internationalization and legacy system integration.
// Prompt: Implement a fallback decoding routine that triggers when DetectEncoding is false and raw data cannot be interpreted as UTF8.
// Tags: qr code, encoding, fallback, aspose.barcode, barcode generation, barcode recognition, windows-1253, utf8

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates QR code generation with custom encoding and decoding with fallback.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR code, reads it without automatic encoding detection,
    /// and decodes the raw bytes using a UTF-8 primary attempt with a Windows-1253 fallback.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "sample_qr.png");

        // Generate a QR code using Windows-1253 (Greek) encoding
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 8;
            string originalText = "AsposeΣΑΩ";
            generator.SetCodeText(originalText, Encoding.GetEncoding(1253));
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Read the barcode with automatic encoding detection turned off
        using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.QR))
        {
            reader.BarcodeSettings.DetectEncoding = false;

            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Display the raw text as returned by the reader
                Console.WriteLine($"Raw CodeText (as read): {result.CodeText}");

                // Decode the raw bytes with a UTF-8 primary attempt and a Windows-1253 fallback
                string fallbackDecoded = DecodeWithFallback(result.CodeBytes);
                Console.WriteLine($"Fallback Decoded Text: {fallbackDecoded}");
            }
        }

        // Clean up temporary files (optional)
        try
        {
            if (File.Exists(barcodePath))
                File.Delete(barcodePath);
            if (Directory.Exists(tempFolder))
                Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program outcome
        }
    }

    /// <summary>
    /// Attempts to decode raw barcode bytes using UTF-8; if decoding fails, falls back to Windows-1253.
    /// </summary>
    /// <param name="rawBytes">The raw byte array obtained from the barcode.</param>
    /// <returns>The decoded string using the appropriate encoding.</returns>
    static string DecodeWithFallback(byte[] rawBytes)
    {
        try
        {
            // Primary attempt: UTF-8 decoding
            return Encoding.UTF8.GetString(rawBytes);
        }
        catch (DecoderFallbackException)
        {
            // Fallback: Windows-1253 decoding for Greek characters
            Encoding fallbackEncoding = Encoding.GetEncoding(1253);
            return fallbackEncoding.GetString(rawBytes);
        }
    }
}