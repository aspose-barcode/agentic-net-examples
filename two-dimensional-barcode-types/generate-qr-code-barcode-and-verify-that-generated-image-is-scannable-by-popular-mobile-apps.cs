// Title: Generate and Validate QR Code Barcode with Aspose.BarCode
// Description: Demonstrates how to create a QR Code image using Aspose.BarCode, save it as PNG, and verify its readability with the built‑in barcode reader.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the BarcodeGenerator class for encoding data into a QR Code and the BarCodeReader class for decoding it. Typical use cases include creating scannable QR codes for URLs, product information, or authentication, and confirming that the generated image can be successfully read by common mobile scanning apps.
/// Prompt: Generate QR Code barcode and verify that generated image is scannable by popular mobile apps.
/// Tags: qr code, barcode generation, barcode recognition, png, aspose.barcode, encode, decode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates QR Code generation and verification using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a QR Code PNG file, then checks if it can be decoded correctly.
    /// </summary>
    static void Main()
    {
        // Define the temporary output file path for the QR Code image.
        string outputPath = Path.Combine(Path.GetTempPath(), "qr_code.png");
        // The text to encode in the QR Code (e.g., a URL).
        string originalText = "https://example.com";

        // ------------------------------
        // Generate QR Code image
        // ------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, originalText))
        {
            // Set error correction level to Medium (Level M) – balances data capacity and resilience.
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;
            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was created successfully.
        if (!File.Exists(outputPath))
        {
            Console.WriteLine("Failed to generate QR code image.");
            return;
        }

        // ------------------------------
        // Decode and validate the QR Code
        // ------------------------------
        bool isScannable = false;
        using (var reader = new BarCodeReader(outputPath, DecodeType.QR))
        {
            // Iterate through all detected barcodes (should be only one in this case).
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Confirm that the decoded text matches the original input.
                if (result != null && result.CodeText == originalText)
                {
                    isScannable = true;
                    break;
                }
            }
        }

        // Output the verification result.
        Console.WriteLine(isScannable
            ? "QR code generated successfully and is scannable."
            : "QR code generated but could not be decoded.");
    }
}