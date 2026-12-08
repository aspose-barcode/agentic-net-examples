// Title: Read GS1 Code128 PNG barcode and save decoded text
// Description: Demonstrates reading a GS1 Code128 barcode from a PNG file with checksum validation disabled and writing the decoded data to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to use BarCodeReader with DecodeType.Code128, configure BarcodeSettings.ChecksumValidation, and extract CodeText. Typical use cases include processing product barcodes (GS1) in inventory or point‑of‑sale systems where developers need to read barcode data without enforcing checksum validation.
// Prompt: Read a supplied GS1 Code128 PNG barcode generated with default checksum settings using ChecksumValidation.Off, and save decoded data to a text file.
// Tags: gs1,code128,barcode,reading,decoding,textfile,aspose.barcode,checksumvalidation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Provides an example that reads a GS1 Code128 barcode from an image file
/// and writes the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional command‑line arguments for input image and output text file.
    /// </summary>
    /// <param name="args">args[0] – input PNG path (default: "gs1_code128.png"); args[1] – output text path (default: "decoded.txt").</param>
    static void Main(string[] args)
    {
        // Determine input and output file paths, using defaults if arguments are missing.
        string inputPath = args.Length > 0 ? args[0] : "gs1_code128.png";
        string outputPath = args.Length > 1 ? args[1] : "decoded.txt";

        // Verify that the input file exists before attempting to read.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        string decodedText = string.Empty;

        // Initialize the barcode reader for Code128 symbology.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.Code128))
        {
            // Disable checksum validation as the barcode was generated with default settings.
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Off;

            // Attempt to read barcodes from the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // If a barcode is found, extract its text; otherwise, inform the user.
            if (results != null && results.Length > 0)
            {
                decodedText = results[0].CodeText ?? string.Empty;
                Console.WriteLine($"Decoded text: {decodedText}");
            }
            else
            {
                Console.WriteLine("No barcode detected.");
            }
        }

        // Write the decoded text to the specified output file, handling any I/O errors.
        try
        {
            File.WriteAllText(outputPath, decodedText);
            Console.WriteLine($"Decoded data saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}