// Title: Decode Code39 barcode with checksum validation and save result to text file
// Description: Demonstrates reading a Code39 PNG image that uses checksum validation, extracting the decoded text, and writing it to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the BarCodeReader class with checksum handling. Typical use cases include batch processing of scanned barcodes, validating data integrity, and exporting decoded values for downstream systems. Developers often need to configure checksum validation, iterate over multiple results, and persist output in common formats like text files.
// Prompt: Read a supplied Code39 PNG barcode generated with enabled checksum settings using ChecksumValidation.Default, and save decoded data to a text file.
// Tags: code39, checksum, barcode recognition, text output, aspose.barcode, decode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program that reads a Code39 barcode image, validates checksum, and writes decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional image and output file paths, performs decoding, and saves results.
    /// </summary>
    /// <param name="args">Command‑line arguments: [0] image path, [1] output text file path.</param>
    static void Main(string[] args)
    {
        // Determine input image path; default to "code39.png" if not provided.
        string imagePath = args.Length > 0 ? args[0] : "code39.png";

        // Determine output text file path; default to "decoded.txt" if not provided.
        string outputPath = args.Length > 1 ? args[1] : "decoded.txt";

        // Verify that the specified image file exists before attempting to read.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize the barcode reader for all supported types using the image file.
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Enable default checksum validation (required for Code39 with checksum enabled).
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;

            // Perform the barcode detection and decoding.
            var results = reader.ReadBarCodes();

            // If no barcodes were detected, inform the user and exit.
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Write each decoded barcode text to the output file.
            using (var writer = new StreamWriter(outputPath, false))
            {
                foreach (var result in results)
                {
                    writer.WriteLine(result.CodeText);
                    Console.WriteLine($"Decoded: {result.CodeText}");
                }
            }

            // Inform the user that the decoded data has been saved.
            Console.WriteLine($"Decoded data saved to: {outputPath}");
        }
    }
}