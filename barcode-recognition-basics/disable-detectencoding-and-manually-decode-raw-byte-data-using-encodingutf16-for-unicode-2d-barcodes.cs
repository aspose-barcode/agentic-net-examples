// Title: Disable DetectEncoding and manually decode UTF-16 bytes for QR barcodes
// Description: Demonstrates generating a QR barcode from raw UTF-16 bytes without ECI, then reading it back with DetectEncoding disabled and manually decoding the raw byte data.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, focusing on Unicode 2D barcode handling. It showcases the use of BarcodeGenerator, BarCodeReader, and related settings such as DetectEncoding. Developers working with international text, custom encoding, or low‑level byte manipulation in QR codes will find this pattern useful for precise control over encoding and decoding processes.
// Prompt: Disable DetectEncoding and manually decode raw byte data using Encoding.UTF16 for Unicode 2D barcodes.
// Tags: qr, unicode, utf-16, detectencoding, barcode, generation, recognition, aspose.barcode

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a QR barcode from raw UTF-16 bytes,
/// reads it back with encoding detection disabled, and manually decodes the data.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR code, reads it, and outputs the decoded text.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // Prepare a temporary folder and file path for the barcode image
        // ------------------------------------------------------------
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string barcodePath = Path.Combine(tempDir, "qr_utf16.png");

        // ------------------------------------------------------------
        // Original Unicode text to encode (includes an emoji)
        // ------------------------------------------------------------
        string originalText = "Hello Unicode 🌟";

        // ------------------------------------------------------------
        // Convert the text to a UTF-16 (little‑endian) byte array
        // ------------------------------------------------------------
        byte[] utf16Bytes = Encoding.Unicode.GetBytes(originalText);

        // ------------------------------------------------------------
        // Generate a QR barcode using the raw UTF-16 bytes (no ECI segment)
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.QR))
        {
            generator.SetCodeText(utf16Bytes);
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // ------------------------------------------------------------
        // Verify that the barcode image was successfully created
        // ------------------------------------------------------------
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // ------------------------------------------------------------
        // Read the barcode with automatic encoding detection turned off
        // ------------------------------------------------------------
        using (var reader = new BarCodeReader(barcodePath, DecodeType.QR))
        {
            reader.BarcodeSettings.DetectEncoding = false;

            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Retrieve the raw byte sequence from the scanned barcode
                byte[] rawBytes = result.CodeBytes;

                // Manually decode the bytes using UTF-16 (Unicode)
                string decodedText = Encoding.Unicode.GetString(rawBytes);

                Console.WriteLine($"Decoded text: {decodedText}");
            }
        }

        // ------------------------------------------------------------
        // Clean up temporary files and directory
        // ------------------------------------------------------------
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempDir);
        }
        catch
        {
            // Ignored – cleanup failures should not affect program outcome
        }
    }
}