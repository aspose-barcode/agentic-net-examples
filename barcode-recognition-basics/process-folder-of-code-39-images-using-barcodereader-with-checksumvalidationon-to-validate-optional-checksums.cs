// Title: Validate Code 39 barcodes with optional checksum using BarCodeReader
// Description: Demonstrates generating Code 39 barcode images, enabling optional checksums, and reading them back with checksum validation turned on.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and the ChecksumValidation setting to verify optional checksums. Developers working with one‑dimensional symbologies often need to generate barcodes with checksums and later validate them during batch processing.
// Prompt: Process a folder of Code 39 images using BarCodeReader with ChecksumValidation.On to validate optional checksums.
// Tags: code39, checksum, barcode, generation, recognition, batch-processing, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Sample program that creates a temporary folder of Code 39 barcode images,
/// enables optional checksum generation, and then reads each image back
/// with checksum validation turned on.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample barcodes
        string tempFolder = Path.Combine(Path.GetTempPath(), "Code39Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate sample Code 39 barcode images with optional checksums
        List<string> imageFiles = new List<string>();
        for (int i = 1; i <= 3; i++)
        {
            string filePath = Path.Combine(tempFolder, $"code39_{i}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code39, $"CODE{i}"))
            {
                // Enable optional checksum generation for each barcode
                generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            imageFiles.Add(filePath);
        }

        Console.WriteLine($"Generated {imageFiles.Count} barcode images in: {tempFolder}");
        Console.WriteLine();

        // Process each generated image with checksum validation turned on
        foreach (string file in imageFiles)
        {
            if (!File.Exists(file))
            {
                Console.WriteLine($"File not found: {file}");
                continue;
            }

            try
            {
                using (var reader = new BarCodeReader(file, DecodeType.Code39))
                {
                    // Enable checksum validation for optional checksum symbologies
                    reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On;

                    // Read all barcodes found in the image
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        Console.WriteLine($"File: {Path.GetFileName(file)}");
                        Console.WriteLine($"CodeType: {result.CodeTypeName}");
                        Console.WriteLine($"CodeText: {result.CodeText}");
                        // OneD extended parameters contain checksum information
                        Console.WriteLine($"Checksum: {result.Extended.OneD.CheckSum}");
                        Console.WriteLine();
                    }
                }
            }
            catch (ArgumentException ex)
            {
                // Handle files that cannot be processed by the reader
                Console.WriteLine($"Skipping file {file}: {ex.Message}");
            }
        }
    }
}