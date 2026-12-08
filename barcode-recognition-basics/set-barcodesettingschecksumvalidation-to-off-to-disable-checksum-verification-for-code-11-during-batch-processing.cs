// Title: Batch processing Code 11 barcodes with checksum validation disabled
// Description: Demonstrates generating multiple Code 11 barcode images and reading them in a batch while turning off checksum verification.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It shows how to use BarcodeGenerator to create 1‑D barcodes, BarCodeReader to decode them, and how to configure BarcodeSettings.ChecksumValidation to disable checksum checks. Typical scenarios include high‑volume scanning where checksum errors are tolerated or pre‑validated data is processed. Developers often need to adjust validation settings, handle multiple files, and extract extended barcode information.
// Prompt: Set BarcodeSettings.ChecksumValidation to Off to disable checksum verification for Code 11 during batch processing.
// Tags: code11, checksumvalidation, batch-processing, barcode-generation, barcode-recognition, csharp, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a set of Code 11 barcode images,
/// then reads them back with checksum validation turned off.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates barcodes, reads them in a batch,
    /// and outputs decoding results to the console.
    /// </summary>
    static void Main()
    {
        // -----------------------------------------------------------------
        // Create a unique temporary folder for batch processing
        // -----------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // -----------------------------------------------------------------
        // Define sample Code 11 barcode texts
        // -----------------------------------------------------------------
        var codeTexts = new List<string> { "123456", "9876543210", "5555555" };
        var barcodeFiles = new List<string>();

        // -----------------------------------------------------------------
        // Generate barcode images and store their file paths
        // -----------------------------------------------------------------
        for (int i = 0; i < codeTexts.Count; i++)
        {
            string filePath = Path.Combine(tempFolder, $"Code11_{i + 1}.png");
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code11, codeTexts[i]))
            {
                // Set X-dimension to 2 pixels for better readability
                generator.Parameters.Barcode.XDimension.Pixels = 2;
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            barcodeFiles.Add(filePath);
        }

        // -----------------------------------------------------------------
        // Batch read the generated barcodes with checksum validation disabled
        // -----------------------------------------------------------------
        foreach (string file in barcodeFiles)
        {
            try
            {
                using (BarCodeReader reader = new BarCodeReader(file, DecodeType.Code11))
                {
                    // Disable checksum verification for Code 11
                    reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Off;

                    // Iterate through all detected barcodes in the image
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        Console.WriteLine($"File: {Path.GetFileName(file)}");
                        Console.WriteLine($"CodeType: {result.CodeTypeName}");
                        Console.WriteLine($"CodeText: {result.CodeText}");
                        Console.WriteLine($"1D Value: {result.Extended.OneD.Value}");
                        Console.WriteLine($"1D CheckSum: {result.Extended.OneD.CheckSum}");
                        Console.WriteLine();
                    }
                }
            }
            catch (ArgumentException ex)
            {
                // Handle cases where the file cannot be read as a barcode
                Console.WriteLine($"Failed to read '{Path.GetFileName(file)}': {ex.Message}");
            }
        }

        // -----------------------------------------------------------------
        // Optional cleanup: delete the temporary folder and its contents
        // -----------------------------------------------------------------
        // Directory.Delete(tempFolder, true);
    }
}