// Title: Enable checksum validation for Code128 barcode generation and verification
// Description: Demonstrates how to generate a Code128 barcode with a checksum, save it as PNG, and then read it back with checksum validation, reporting any verification failures.
// Category-Description: This example belongs to the Aspose.BarCode barcode creation and verification category. It showcases the use of BarcodeGenerator for encoding, BarCodeReader for decoding, and related settings such as checksum enablement and validation. Typical use cases include generating machine‑readable labels and ensuring data integrity during scanning, which developers frequently need when integrating barcode workflows into .NET applications.
// Prompt: Enable checksum validation for Code128 barcodes and report any verification failures during processing.
// Tags: code128, checksum, validation, barcode-generation, barcode-recognition, aspose.barcode, png, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Code128 barcode with checksum and validating it using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a barcode, validates checksum, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary directory and file path for the barcode image
        string tempDir = Path.Combine(Path.GetTempPath(), "ChecksumDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string barcodePath = Path.Combine(tempDir, "code128.png");

        // Generate a Code128 barcode with checksum enabled
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "ABC123"))
        {
            // Enable checksum generation (required for Code128)
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;
            // Save the barcode as a PNG image
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image file was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read the barcode image with checksum validation turned on
        using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            // Activate checksum validation during decoding
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On;

            bool anyResult = false;
            // Iterate through all detected barcodes (should be only one)
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                anyResult = true;
                Console.WriteLine("Checksum validation succeeded.");
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
                Console.WriteLine($"1D Value: {result.Extended.OneD.Value}");
                Console.WriteLine($"1D CheckSum: {result.Extended.OneD.CheckSum}");
            }

            // If no barcode was read, report a validation failure
            if (!anyResult)
            {
                Console.WriteLine("Checksum validation failed: no barcode detected or checksum mismatch.");
            }
        }

        // Clean up temporary files (optional)
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempDir);
        }
        catch
        {
            // Ignore any errors that occur during cleanup
        }
    }
}