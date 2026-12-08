// Title: Read QR Code version and error correction level from detected barcodes
// Description: Demonstrates generating QR code images with specific versions and error correction levels, then reading those images to extract the version and error correction information.
// Category-Description: This example belongs to the Aspose.BarCode QR code generation and recognition category. It showcases the use of BarcodeGenerator for creating QR codes with custom QRVersion and QRErrorLevel settings, and BarCodeReader for decoding QR symbols and accessing extended QR metadata such as version and error correction level. Developers working with QR code customization, validation, or analytics commonly use these APIs to control QR encoding parameters and retrieve detailed decoding data.
/// Prompt: Read QR Code version and error correction level from each detected QR barcode.
/// Tags: qr code, version, error correction level, barcode generation, barcode recognition, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Generates sample QR codes with specific versions and error correction levels,
/// then reads each image to display the encoded text, version, and error correction level.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates temporary QR images, reads them, and prints QR metadata.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for sample QR code images
        string tempDir = Path.Combine(Path.GetTempPath(), "QRDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define sample QR codes with different versions and error correction levels
        var samples = new[]
        {
            new { FileName = "qr1.png", Version = QRVersion.Version05, ErrorLevel = QRErrorLevel.LevelL },
            new { FileName = "qr2.png", Version = QRVersion.Version10, ErrorLevel = QRErrorLevel.LevelM },
            new { FileName = "qr3.png", Version = QRVersion.Version20, ErrorLevel = QRErrorLevel.LevelH }
        };

        // Generate QR code images based on the defined samples
        foreach (var s in samples)
        {
            string filePath = Path.Combine(tempDir, s.FileName);
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample_" + s.FileName))
            {
                // Set QR version and error correction level before saving
                generator.Parameters.Barcode.QR.Version = s.Version;
                generator.Parameters.Barcode.QR.ErrorLevel = s.ErrorLevel;
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
        }

        Console.WriteLine("Reading QR codes and extracting version & error correction level:");

        // Read each generated QR code and output its version and error correction level
        foreach (var s in samples)
        {
            string filePath = Path.Combine(tempDir, s.FileName);
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                continue;
            }

            using (var reader = new BarCodeReader(filePath, DecodeType.QR))
            {
                var results = reader.ReadBarCodes();
                foreach (var result in results)
                {
                    Console.WriteLine($"File: {s.FileName}");
                    Console.WriteLine($"  CodeText: {result.CodeText}");
                    Console.WriteLine($"  Version: {result.Extended.QR.Version}");
                    Console.WriteLine($"  ErrorLevel: {result.Extended.QR.ErrorLevel}");
                }
            }
        }
    }
}