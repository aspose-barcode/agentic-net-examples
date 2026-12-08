// Title: Read Code39 PNG barcode with checksum validation disabled and save decoded text
// Description: This example reads a Code39 barcode image where checksum validation is turned off, extracts the encoded text, and writes it to a plain‑text file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition using BarCodeReader, focusing on checksum handling (ChecksumValidation). Typical scenarios include processing scanned barcodes that may have checksum errors or when the checksum is intentionally ignored. Developers often use DecodeType, BarcodeSettings, and result iteration to retrieve data from images in automation pipelines.
// Prompt: Read a supplied Code39 PNG barcode generated with enabled checksum settings using ChecksumValidation.Off, and save decoded data to a text file.
// Tags: code39, barcode, reading, checksum, text file, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates reading a Code39 barcode image with checksum validation disabled and saving the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Reads the barcode, disables checksum validation, and writes the result.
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

        // Variable to accumulate decoded barcode texts
        string decodedText = string.Empty;

        // Initialize the barcode reader for Code39 symbology
        using (var reader = new BarCodeReader(inputPath, DecodeType.Code39))
        {
            // Disable checksum validation as the barcode was generated with checksum enabled
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Off;

            // Iterate through all detected barcodes in the image
            foreach (var result in reader.ReadBarCodes())
            {
                // Append non‑empty decoded text to the result string
                if (!string.IsNullOrEmpty(result.CodeText))
                {
                    decodedText += result.CodeText + Environment.NewLine;
                }
            }
        }

        // Attempt to write the accumulated decoded text to the output file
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