// Title: Read Code39 barcode with checksum validation and save decoded text
// Description: This example reads a Code39 PNG image that was generated with checksum enabled, validates the checksum during decoding, and writes the extracted text to a file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition using BarCodeReader. It shows how to configure checksum validation (ChecksumValidation.On), select a specific symbology (DecodeType.Code39), and handle the decoded result. Typical for applications that need to process scanned barcodes, verify data integrity, and store results in a persistent format. Developers often use these APIs for inventory, shipping, and point‑of‑sale systems.
// Prompt: Read a supplied Code39 PNG barcode generated with enabled checksum settings using ChecksumValidation.On, and save decoded data to a text file.
// Tags: code39, barcode, read, checksum, text file, aspose.barcode, decoding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program that reads a Code39 barcode image with checksum validation and writes the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional input and output file paths, decodes the barcode, and saves the result.
    /// </summary>
    /// <param name="args">Command‑line arguments: [0] input image path, [1] output text file path.</param>
    static void Main(string[] args)
    {
        // Determine input and output paths, using defaults if not provided
        string inputPath = args.Length > 0 ? args[0] : "Code39.png";
        string outputPath = args.Length > 1 ? args[1] : "decoded.txt";

        // Verify that the input file exists before attempting to read
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Specify that we want to decode Code39 symbology
        BaseDecodeType decodeType = DecodeType.Code39;

        // Create a barcode reader for the image and set checksum validation on
        using (var reader = new BarCodeReader(inputPath, decodeType))
        {
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On;

            // Perform the decoding operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcode was found, inform the user and exit
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Extract the decoded text from the first result
            string decodedText = results[0].CodeText ?? string.Empty;

            // Write the decoded text to the specified output file
            try
            {
                File.WriteAllText(outputPath, decodedText);
                Console.WriteLine($"Decoded text saved to {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write output file: {ex.Message}");
            }
        }
    }
}