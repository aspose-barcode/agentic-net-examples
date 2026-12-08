// Title: Read GS1 Code128 barcode and save decoded text
// Description: This example reads a GS1 Code128 PNG image using Aspose.BarCode with default checksum validation and writes the extracted data to a text file.
// Category-Description: Demonstrates barcode recognition with Aspose.BarCode.BarCodeRecognition. It shows how to configure DecodeType, set ChecksumValidation, and process BarCodeResult objects. Typical for developers needing to extract data from scanned images in inventory, logistics, or retail applications. This snippet belongs to a collection of examples on reading various symbologies and handling decoded output.
// Prompt: Read a supplied GS1 Code128 PNG barcode generated with default checksum settings using ChecksumValidation.Default, and save decoded data to a text file.
// Tags: barcode,code128,gs1,read,decode,textfile,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a GS1 Code128 barcode image and saving the decoded text.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads the barcode, validates checksum with default settings, and writes the result to a file.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths
        string inputPath = "gs1_code128.png";
        string outputPath = "decoded.txt";

        // Verify that the input image exists
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        string decodedText = string.Empty;

        // Initialize the barcode reader for Code128 symbology
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.Code128))
        {
            // Use default checksum validation as required
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;

            // Read barcodes and capture the first result
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                decodedText = result.CodeText;
                break; // assume first result is sufficient
            }
        }

        // Attempt to write the decoded text to the output file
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