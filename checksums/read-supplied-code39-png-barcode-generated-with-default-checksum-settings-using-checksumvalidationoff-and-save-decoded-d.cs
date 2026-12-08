// Title: Decode Code39 PNG barcode and save result to text file
// Description: Demonstrates reading a Code39 barcode image with checksum validation disabled and writing the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to use BarCodeReader with DecodeType, configure BarcodeSettings.ChecksumValidation, and process multiple results. Typical use cases include batch decoding of scanned barcodes and exporting data for downstream processing. Developers often need to disable checksum validation when reading barcodes generated with default settings.
// Prompt: Read a supplied Code39 PNG barcode generated with default checksum settings using ChecksumValidation.Off, and save decoded data to a text file.
// Tags: code39, barcode, decoding, checksumvalidation, textfile, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Program that reads a Code39 barcode image, disables checksum validation, and writes decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Performs barcode reading and file output.
    /// </summary>
    static void Main()
    {
        // Define input image path and output text file path
        string inputImagePath = "code39.png";
        string outputTextPath = "decoded.txt";

        // Verify that the input image exists before proceeding
        if (!File.Exists(inputImagePath))
        {
            Console.WriteLine($"Input file not found: {inputImagePath}");
            return;
        }

        // Initialize the barcode reader for all supported types
        using (var reader = new BarCodeReader(inputImagePath, DecodeType.AllSupportedTypes))
        {
            // Disable checksum validation to match the barcode generation settings
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Off;

            // Read all barcodes present in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were detected, inform the user and exit
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Write each decoded barcode text to the output file
            using (var writer = new StreamWriter(outputTextPath, false))
            {
                foreach (var result in results)
                {
                    writer.WriteLine(result.CodeText);
                }
            }

            // Notify the user that the operation completed successfully
            Console.WriteLine($"Decoded data written to {outputTextPath}");
        }
    }
}