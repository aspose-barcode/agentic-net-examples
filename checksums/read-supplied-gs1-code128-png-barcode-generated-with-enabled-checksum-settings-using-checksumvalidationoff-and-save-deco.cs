// Title: Decode GS1 Code128 PNG with checksum validation disabled and save result
// Description: Demonstrates reading a GS1 Code128 barcode from a PNG file, turning off checksum validation, and writing the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category. It shows how to use BarCodeReader with DecodeType.Code128, configure BarcodeSettings.ChecksumValidation, and process BarCodeResult objects. Typical use cases include extracting data from GS1-128 barcodes in logistics or retail applications where checksum validation may need to be disabled. Developers often need to read barcodes from images and persist the decoded information.
// Prompt: Read a supplied GS1 Code128 PNG barcode generated with enabled checksum settings using ChecksumValidation.Off, and save decoded data to a text file.
// Tags: gs1,code128,barcode,decoding,textfile,aspose.barcode,checksumvalidation,read

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a GS1 Code128 barcode from an image,
/// disables checksum validation, and writes the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Paths for the input image and output text file
        string imagePath = "gs1code128.png";
        string outputPath = "decoded.txt";

        // Verify that the barcode image exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        try
        {
            // Initialize the barcode reader for Code128 symbology
            using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
            {
                // Disable checksum validation as the barcode was generated with checksum enabled
                reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Off;

                // Collect decoded strings from all detected barcodes
                var decodedLines = new System.Collections.Generic.List<string>();

                // Iterate through each detected barcode result
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    if (!string.IsNullOrEmpty(result.CodeText))
                    {
                        decodedLines.Add(result.CodeText);
                        Console.WriteLine($"Decoded: {result.CodeText}");
                    }
                }

                // If any barcodes were decoded, write them to the output file
                if (decodedLines.Count > 0)
                {
                    File.WriteAllLines(outputPath, decodedLines);
                    Console.WriteLine($"Decoded data saved to: {outputPath}");
                }
                else
                {
                    Console.WriteLine("No barcode detected.");
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}