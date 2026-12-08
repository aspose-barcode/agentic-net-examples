// Title: Read Code39 barcode with checksum validation and save result
// Description: Demonstrates how to read a Code39 barcode image using Aspose.BarCode with default checksum validation and write the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader, DecodeType, and ChecksumValidation to extract data from images. Typical use cases include processing scanned documents, inventory labels, or any Code39 symbology where checksum verification is required. Developers often need to read barcodes, validate them, and persist the results for downstream processing.
// Prompt: Read a Code39 barcode image with checksum validation Default and write decoded text to a file.
// Tags: code39, checksum, barcode reading, file output, aspose.barcode, barcoderecognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program to read a Code39 barcode with default checksum validation and write the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads the barcode image, validates checksum, and saves the decoded text.
    /// </summary>
    static void Main()
    {
        // Define input image path and output text file path
        string inputPath = "code39.png";
        string outputPath = "decoded.txt";

        // Verify that the input file exists before attempting to read
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize the barcode reader for Code39 symbology
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.Code39))
        {
            // Set checksum validation mode to Default
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;

            // Read all barcodes found in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // If at least one barcode is detected, write its text to the output file
            if (results.Length > 0)
            {
                string decodedText = results[0].CodeText ?? string.Empty;
                File.WriteAllText(outputPath, decodedText);
                Console.WriteLine($"Decoded text written to {outputPath}");
            }
            else
            {
                Console.WriteLine("No barcode detected.");
            }
        }
    }
}