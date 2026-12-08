// Title: Demonstrate default checksum validation when reading mixed‑symbology barcodes
// Description: This example generates Code11 and Code39 barcodes, then reads them using ChecksumValidation.Default to show how the default checksum handling works for required and optional checksums.
// Category-Description: Shows Aspose.BarCode barcode generation and recognition, focusing on checksum validation across multiple symbologies. It uses BarcodeGenerator, BarCodeReader, and related settings, typical for developers needing to verify barcode integrity when processing mixed‑type images. Ideal for tutorials on barcode reading best practices.
// Prompt: Apply ChecksumValidation.Default to enforce default checksum handling when reading mixed‑symbology images.
// Tags: barcode symbology, checksum validation, mixed symbology, generation, recognition, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Generates sample barcodes and demonstrates reading them with default checksum validation.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates temporary barcode images, reads them with default checksum handling,
    /// and cleans up the generated files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for generated barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "ChecksumDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the generated barcodes
        string code11Path = Path.Combine(tempFolder, "code11.png");
        string code39Path = Path.Combine(tempFolder, "code39.png");

        // Generate a Code11 barcode (obligatory checksum)
        using (var generator = new BarcodeGenerator(EncodeTypes.Code11, "123456"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Save(code11Path, BarCodeImageFormat.Png);
        }

        // Generate a Code39 barcode (optional checksum)
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "ABC123"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Save(code39Path, BarCodeImageFormat.Png);
        }

        // List of generated files to read
        string[] barcodeFiles = new[] { code11Path, code39Path };

        // Read each barcode with ChecksumValidation.Default
        foreach (string filePath in barcodeFiles)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                continue;
            }

            using (var reader = new BarCodeReader(filePath, DecodeType.AllSupportedTypes))
            {
                // Apply default checksum validation (required for Code11, optional for Code39)
                reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;

                BarCodeResult[] results = reader.ReadBarCodes();
                if (results.Length == 0)
                {
                    Console.WriteLine($"No barcode detected in {Path.GetFileName(filePath)}.");
                }
                else
                {
                    foreach (var result in results)
                    {
                        Console.WriteLine($"File: {Path.GetFileName(filePath)}");
                        Console.WriteLine($"  CodeType: {result.CodeTypeName}");
                        Console.WriteLine($"  CodeText: {result.CodeText}");
                    }
                }
            }
        }

        // Clean up temporary files and folder
        try
        {
            foreach (string file in barcodeFiles)
            {
                if (File.Exists(file))
                {
                    File.Delete(file);
                }
            }
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore any cleanup errors
        }
    }
}