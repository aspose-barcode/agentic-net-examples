// Title: Read Code93 PNG barcode with checksum validation disabled and save decoded text
// Description: Demonstrates reading a Code93 barcode image using Aspose.BarCode with checksum validation turned off, then writing the decoded data to a text file.
// Category-Description: This example belongs to the barcode reading and decoding category of Aspose.BarCode. It showcases the BarCodeReader class with DecodeType.Code93, configuring BarcodeSettings.ChecksumValidation, and handling results via BarCodeResult. Typical use cases include extracting data from scanned images, processing barcodes with optional checksum handling, and persisting decoded information for downstream processing.
// Prompt: Read a supplied Code93 PNG barcode generated with enabled checksum settings using ChecksumValidation.Off, and save decoded data to a text file.
// Tags: code93, barcode, reading, checksum, text file, aspose.barcode, decode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a Code93 barcode image with checksum validation disabled
/// and writes the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Locates the input PNG, configures the reader, extracts the barcode text,
    /// and saves it to a text file.
    /// </summary>
    static void Main()
    {
        // Build full paths for input image and output text file
        string inputFile = Path.Combine(Directory.GetCurrentDirectory(), "code93.png");
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "decoded.txt");

        // Verify that the input file exists before attempting to read
        if (!File.Exists(inputFile))
        {
            Console.WriteLine($"Input file not found: {inputFile}");
            return;
        }

        try
        {
            // Initialize BarCodeReader for Code93 symbology
            using (BarCodeReader reader = new BarCodeReader(inputFile, DecodeType.Code93))
            {
                // Disable checksum validation as the barcode was generated with checksum enabled
                reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Off;

                bool decoded = false;

                // Iterate through detected barcodes (expecting a single result)
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Write the decoded text to the output file (empty string if null)
                    File.WriteAllText(outputFile, result.CodeText ?? string.Empty);
                    decoded = true;
                    break; // Stop after first barcode is processed
                }

                if (!decoded)
                {
                    // No barcode found – create an empty output file and inform the user
                    Console.WriteLine("No barcode detected.");
                    File.WriteAllText(outputFile, string.Empty);
                }
                else
                {
                    Console.WriteLine($"Decoded data saved to: {outputFile}");
                }
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during reading or file operations
            Console.WriteLine($"Error during barcode reading: {ex.Message}");
        }
    }
}