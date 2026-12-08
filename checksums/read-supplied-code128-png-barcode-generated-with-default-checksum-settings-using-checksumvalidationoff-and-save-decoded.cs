// Title: Read Code128 PNG barcode and save decoded text
// Description: Demonstrates how to read a Code128 barcode from a PNG image using Aspose.BarCode and write the decoded value to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with DecodeType.Code128 and configuring checksum validation. Typical scenarios include extracting data from scanned product labels or inventory tags, where developers need to decode barcodes and persist the result for further processing. The snippet shows how to set BarcodeSettings.ChecksumValidation, read barcodes, and handle output files.
// Prompt: Read a supplied Code128 PNG barcode generated with default checksum settings using ChecksumValidation.Off, and save decoded data to a text file.
// Tags: code128, barcode, read, decode, text file, aspose.barcode, checksumvalidation, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a Code128 barcode from a PNG image and saving the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional image path argument, decodes the barcode, and writes result to a .txt file.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the input image path.</param>
    static void Main(string[] args)
    {
        // Determine input file path: use first argument if provided, otherwise default to "Code128.png"
        string inputPath = args.Length > 0 ? args[0] : "Code128.png";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Create output file path by changing the input file's extension to .txt
        string outputPath = Path.ChangeExtension(inputPath, ".txt");

        // Initialize the barcode reader for Code128 symbology
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.Code128))
        {
            // Disable checksum validation as the barcode was generated with default settings
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Off;

            // Attempt to read barcodes from the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were detected, inform the user and exit
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected in the image.");
                return;
            }

            // Extract the decoded text from the first detected barcode
            string decodedText = results[0].CodeText ?? string.Empty;

            // Write the decoded text to the output file, handling any I/O errors
            try
            {
                File.WriteAllText(outputPath, decodedText);
                Console.WriteLine($"Decoded text saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write output file: {ex.Message}");
            }
        }
    }
}