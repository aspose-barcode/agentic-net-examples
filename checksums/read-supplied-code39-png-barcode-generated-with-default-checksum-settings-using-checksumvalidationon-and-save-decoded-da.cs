// Title: Decode Code39 barcode from PNG and write result to text file
// Description: Demonstrates reading a Code39 barcode image with checksum validation enabled and saving the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader with DecodeType.Code39, configure checksum validation, and process multiple results. Developers commonly need to extract data from scanned barcodes in images and persist the information for further processing or reporting.
// Prompt: Read a supplied Code39 PNG barcode generated with default checksum settings using ChecksumValidation.On, and save decoded data to a text file.
// Tags: code39, barcode, decoding, checksum, text file, aspose.barcode, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a Code39 barcode image with checksum validation and writing the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads "code39.png", decodes all Code39 barcodes, and writes their text to "decoded.txt".
    /// </summary>
    static void Main()
    {
        // Define input image path and output text file path
        string inputPath = "code39.png";
        string outputPath = "decoded.txt";

        // Verify that the input file exists before attempting to read it
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize the barcode reader for Code39 symbology
        using (var reader = new BarCodeReader(inputPath, DecodeType.Code39))
        {
            // Enable checksum validation as required by the example
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On;

            // Read all barcodes found in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded barcode text to the output file
            using (var writer = new StreamWriter(outputPath, false))
            {
                foreach (var result in results)
                {
                    writer.WriteLine(result.CodeText);
                }
            }
        }
    }
}