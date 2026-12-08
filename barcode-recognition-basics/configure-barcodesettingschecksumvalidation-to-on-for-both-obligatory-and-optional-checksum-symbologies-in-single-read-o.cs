// Title: Read Multiple Barcodes with Checksum Validation Enabled
// Description: Demonstrates generating Code11 and Code39 barcodes, then reading them in a single operation with checksum validation turned on for both obligatory and optional checksum symbologies.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to configure BarcodeSettings.ChecksumValidation for a mixed set of symbologies. It uses the BarCodeReader, BarcodeGenerator, and related settings classes to illustrate typical scenarios where developers need to validate checksums across different barcode types in one read pass.
// Prompt: Configure BarcodeSettings.ChecksumValidation to On for both obligatory and optional checksum symbologies in a single read operation.
// Tags: barcode symbology, read operation, checksum validation, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Sample program that generates barcodes with and without mandatory checksums,
/// then reads them using a single configuration that validates checksums for all supported types.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a temporary directory for sample barcode images
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Paths for the generated barcode images
        string code11Path = Path.Combine(tempDir, "Code11.png");
        string code39Path = Path.Combine(tempDir, "Code39.png");

        // Generate a barcode with obligatory checksum (Code11)
        using (var generator = new BarcodeGenerator(EncodeTypes.Code11, "123456"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Save(code11Path, BarCodeImageFormat.Png);
        }

        // Generate a barcode with optional checksum (Code39)
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "123456"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            // Enable checksum generation for demonstration (optional)
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;
            generator.Save(code39Path, BarCodeImageFormat.Png);
        }

        // Read both barcodes using a single configuration (ChecksumValidation.On)
        string[] files = new[] { code11Path, code39Path };
        foreach (string file in files)
        {
            // Verify that the file exists before attempting to read
            if (!File.Exists(file))
            {
                Console.WriteLine($"File not found: {file}");
                continue;
            }

            // Initialize the reader for all supported barcode types
            using (var reader = new BarCodeReader(file, DecodeType.AllSupportedTypes))
            {
                // Enable checksum validation for both obligatory and optional checksum symbologies
                reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On;

                Console.WriteLine($"Reading barcode from: {Path.GetFileName(file)}");
                // Iterate through all detected barcodes in the image
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    Console.WriteLine($"  CodeType: {result.CodeTypeName}");
                    Console.WriteLine($"  CodeText: {result.CodeText}");
                }
            }
        }

        // Clean up temporary files and directory
        try
        {
            Directory.Delete(tempDir, true);
        }
        catch
        {
            // Ignore any cleanup errors
        }
    }
}