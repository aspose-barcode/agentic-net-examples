// Title: Read Code11 PNG barcode with checksum disabled and save decoded text
// Description: This example shows how to decode a Code11 barcode image using Aspose.BarCode with checksum validation turned off, then write the extracted data to a text file.
// Category-Description: The sample belongs to the barcode reading and decoding category of Aspose.BarCode. It demonstrates using BarCodeReader, DecodeType, and BarcodeSettings to process images, a common task for applications that need to extract data from scanned barcodes such as inventory, shipping, or manufacturing labels. Developers often need to control checksum validation and persist decoded values for further processing.
// Prompt: Read a supplied Code11 PNG barcode generated with default checksum settings using ChecksumValidation.Off, and save decoded data to a text file.
// Tags: code11, barcode, read, decode, checksumvalidation, textfile, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a Code11 barcode image with checksum validation disabled and saving the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional input and output file paths, decodes the barcode, and writes the result.
    /// </summary>
    /// <param name="args">Command‑line arguments: [0] input image path, [1] output text file path.</param>
    static void Main(string[] args)
    {
        // Determine input and output file paths, using defaults if not provided.
        string inputPath = args.Length > 0 ? args[0] : "code11.png";
        string outputPath = args.Length > 1 ? args[1] : "decoded.txt";

        // Verify that the input image exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        string decodedText = string.Empty;

        // Create a BarCodeReader for Code11 symbology and disable checksum validation.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.Code11))
        {
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Off;

            // Read the first barcode found in the image.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                decodedText = result.CodeText;
                break;
            }
        }

        // Write the decoded text to the specified output file.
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