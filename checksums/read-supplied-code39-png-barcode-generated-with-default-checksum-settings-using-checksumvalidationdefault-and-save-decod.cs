// Title: Decode a Code39 PNG barcode with default checksum and save result to text file
// Description: Demonstrates reading a Code39 barcode image using Aspose.BarCode, applying the default checksum validation, and writing the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to use BarCodeReader with DecodeType.Code39 and configure BarcodeSettings.ChecksumValidation. Typical use cases include extracting data from scanned barcode images and persisting the information for further processing. Developers often need to validate checksums, handle missing files, and output decoded values in various formats.
// Prompt: Read a supplied Code39 PNG barcode generated with default checksum settings using ChecksumValidation.Default, and save decoded data to a text file.
// Tags: code39, barcode, decoding, checksum, aspose.barcode, file-io

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program to read a Code39 barcode image, validate checksum, and write decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads the barcode from "Code39.png", validates using default checksum, and writes the result to "DecodedData.txt".
    /// </summary>
    /// <param name="args">Command-line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define input image path and output text file path
        string inputPath = "Code39.png";
        string outputPath = "DecodedData.txt";

        // Verify that the input file exists before attempting to read
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize the barcode reader for Code39 symbology
        using (var reader = new BarCodeReader(inputPath, DecodeType.Code39))
        {
            // Set checksum validation to the default behavior
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;

            // Perform the barcode reading operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // If a barcode was successfully decoded, write its text to the output file
            if (results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText))
            {
                File.WriteAllText(outputPath, results[0].CodeText);
                Console.WriteLine($"Decoded text saved to {outputPath}");
            }
            else
            {
                // No barcode detected or decoded text is empty
                Console.WriteLine("No barcode detected.");
            }
        }
    }
}