// Title: Generate and Read Code11 Barcode with Checksum Validation Options
// Description: Demonstrates creating a Code11 barcode image, then reading it twice—once with default checksum validation and once with validation turned off to show false‑positive detection.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader with BarcodeSettings.ChecksumValidation to control checksum verification. Typical use cases include validating barcode integrity during scanning or intentionally disabling validation to detect false positives. Developers working with one‑dimensional symbologies often need to adjust checksum handling for custom workflows.
// Prompt: Generate a barcode with BarcodeGenerator, then read it using ChecksumValidation.Off to observe false positive detections.
// Tags: code11, checksumvalidation, barcode generation, barcode recognition, one-dimensional, aspose.barcode, png, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code11 barcode, reads it with default checksum validation,
/// then reads it again with checksum validation turned off to illustrate false‑positive detection.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode image, performs two reads with different
    /// checksum validation settings, and cleans up the temporary file.
    /// </summary>
    static void Main()
    {
        // Define a temporary file path for the generated barcode image.
        string tempPath = Path.Combine(Path.GetTempPath(), "code11.png");

        // ------------------------------------------------------------
        // Generate a Code11 barcode with a valid checksum and save it.
        // ------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code11, "123456"))
        {
            // Set the X‑dimension (module width) to 2 pixels for better visibility.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the barcode as a PNG image to the temporary location.
            generator.Save(tempPath, BarCodeImageFormat.Png);
        }

        // ------------------------------------------------------------
        // Read the barcode using the default checksum validation setting.
        // This should succeed because the barcode was generated correctly.
        // ------------------------------------------------------------
        Console.WriteLine("Reading with ChecksumValidation.Default:");
        using (BarCodeReader readerDefault = new BarCodeReader(tempPath, DecodeType.Code11))
        {
            // Ensure the reader uses the default checksum validation behavior.
            readerDefault.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;

            // Iterate over all detected barcodes (there should be one).
            foreach (BarCodeResult result in readerDefault.ReadBarCodes())
            {
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
                Console.WriteLine($"Checksum (OneD): {result.Extended.OneD.CheckSum}");
            }
        }

        // ------------------------------------------------------------
        // Read the same barcode with checksum validation turned off.
        // This allows false‑positive detections to be observed.
        // ------------------------------------------------------------
        Console.WriteLine("\nReading with ChecksumValidation.Off (false positive detection allowed):");
        using (BarCodeReader readerOff = new BarCodeReader(tempPath, DecodeType.Code11))
        {
            // Disable checksum validation for this read operation.
            readerOff.BarcodeSettings.ChecksumValidation = ChecksumValidation.Off;

            // Iterate over all detected barcodes.
            foreach (BarCodeResult result in readerOff.ReadBarCodes())
            {
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
                Console.WriteLine($"Checksum (OneD): {result.Extended.OneD.CheckSum}");
            }
        }

        // ------------------------------------------------------------
        // Clean up: delete the temporary barcode image file.
        // ------------------------------------------------------------
        if (File.Exists(tempPath))
        {
            try
            {
                File.Delete(tempPath);
            }
            catch
            {
                // Suppress any exceptions during cleanup to avoid breaking the example.
            }
        }
    }
}