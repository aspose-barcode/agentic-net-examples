// Title: Checksum Validation Demo for Code39 Barcodes
// Description: Demonstrates generating a Code39 barcode without checksum and reading it with checksum validation both disabled and enabled, showing handling of checksum failures.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It illustrates how to work with optional checksum symbologies using the BarcodeGenerator and BarCodeReader classes. Developers commonly need to generate barcodes, control checksum settings, and validate them during scanning, especially when handling checksum failures gracefully.
// Prompt: Implement error handling for checksum failures when ChecksumValidation.On is set for optional checksum symbologies.
// Tags: barcode symbology, checksum validation, code39, generation, recognition, aspose.barcode, image output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates barcode generation without checksum and subsequent reading with checksum validation
/// enabled and disabled, handling possible checksum failures.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a Code39 barcode, reads it with different checksum
    /// validation settings, and cleans up the temporary image file.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary file path for the generated barcode image
        string tempPath = Path.Combine(Path.GetTempPath(), "ChecksumDemo.png");

        // ------------------------------------------------------------
        // Generate a Code39 barcode without an optional checksum
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "12345"))
        {
            // Disable checksum for the optional checksum symbology
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.No;
            // Save the barcode image as PNG
            generator.Save(tempPath, BarCodeImageFormat.Png);
            Console.WriteLine($"Barcode saved to: {tempPath}");
        }

        // ------------------------------------------------------------
        // Read the barcode with checksum validation set to Default (no validation)
        // ------------------------------------------------------------
        Console.WriteLine("\nReading with ChecksumValidation.Default (no validation):");
        using (var reader = new BarCodeReader(tempPath, DecodeType.Code39))
        {
            // Set checksum validation mode to Default (no validation)
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;
            var results = reader.ReadBarCodes();

            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
            }
            else
            {
                foreach (var result in results)
                {
                    Console.WriteLine($"CodeType: {result.CodeTypeName}");
                    Console.WriteLine($"CodeText: {result.CodeText}");
                }
            }
        }

        // ------------------------------------------------------------
        // Read the barcode with checksum validation set to On (validation enabled)
        // ------------------------------------------------------------
        Console.WriteLine("\nReading with ChecksumValidation.On (validation enabled):");
        using (var reader = new BarCodeReader(tempPath, DecodeType.Code39))
        {
            // Enable checksum validation; expect failure because checksum was not generated
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On;
            var results = reader.ReadBarCodes();

            if (results.Length == 0)
            {
                // Handle checksum validation failure gracefully
                Console.WriteLine("Checksum validation failed: no barcode returned.");
            }
            else
            {
                foreach (var result in results)
                {
                    Console.WriteLine($"CodeType: {result.CodeTypeName}");
                    Console.WriteLine($"CodeText: {result.CodeText}");
                }
            }
        }

        // ------------------------------------------------------------
        // Clean up the temporary barcode image file
        // ------------------------------------------------------------
        try
        {
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
                Console.WriteLine($"\nTemporary file deleted: {tempPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to delete temporary file: {ex.Message}");
        }
    }
}