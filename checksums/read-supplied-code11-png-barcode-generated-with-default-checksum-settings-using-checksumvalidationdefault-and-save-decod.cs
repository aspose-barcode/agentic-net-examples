// Title: Decode Code11 barcode from PNG and save result to text file
// Description: Demonstrates reading a Code11 barcode image using Aspose.BarCode, applying default checksum validation, and writing the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the BarCodeReader class for decoding barcodes. Typical use cases include extracting data from scanned images or files in automation pipelines. Developers often need to configure checksum validation, select specific symbologies, and persist decoded results.
// Prompt: Read a supplied Code11 PNG barcode generated with default checksum settings using ChecksumValidation.Default, and save decoded data to a text file.
// Tags: code11, barcode, decoding, checksumvalidation, file-io, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program to read a Code11 barcode from an image file and write the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional input and output file paths, reads the barcode, and saves the result.
    /// </summary>
    /// <param name="args">Command‑line arguments: [0] input image path, [1] output text file path.</param>
    static void Main(string[] args)
    {
        // Determine input and output paths, using defaults if not provided.
        string inputPath = args.Length > 0 ? args[0] : "Code11.png";
        string outputPath = args.Length > 1 ? args[1] : "decoded.txt";

        // Verify that the input file exists before attempting to read.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize the barcode reader for Code11 symbology.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.Code11))
        {
            // Apply default checksum validation as required by the example.
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;

            bool decoded = false;

            // Iterate through detected barcodes (expecting only one).
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                try
                {
                    // Write the decoded text to the specified output file.
                    File.WriteAllText(outputPath, result.CodeText ?? string.Empty);
                    Console.WriteLine($"Decoded text saved to {outputPath}");
                }
                catch (Exception ex)
                {
                    // Report any I/O errors encountered while writing the file.
                    Console.WriteLine($"Failed to write output file: {ex.Message}");
                }

                decoded = true;
                break; // Only need the first result.
            }

            // Inform the user if no barcode was detected.
            if (!decoded)
            {
                Console.WriteLine("No barcode detected in the image.");
            }
        }
    }
}