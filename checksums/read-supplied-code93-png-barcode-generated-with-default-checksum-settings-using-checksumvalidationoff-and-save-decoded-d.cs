// Title: Read Code93 barcode from PNG and save decoded text
// Description: Demonstrates how to load a PNG image containing a Code93 barcode, disable checksum validation, decode the barcode, and write the resulting text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category. It shows how to use the BarCodeReader class with a specific BaseDecodeType (Code93) and configure BarcodeSettings such as ChecksumValidation. Typical scenarios include batch processing of scanned images, extracting data from inventory labels, or integrating barcode reading into automated workflows. Developers often need to adjust validation settings and persist decoded values for further processing.
// Prompt: Read a supplied Code93 PNG barcode generated with default checksum settings using ChecksumValidation.Off, and save decoded data to a text file.
// Tags: code93, barcode, decode, text file, checksumvalidation, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program to read a Code93 barcode from an image and write the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads the barcode, disables checksum validation, and saves the decoded text.
    /// </summary>
    static void Main()
    {
        // Define input image path and output text file path
        string inputImagePath = "code93.png";
        string outputTextPath = "decoded.txt";

        // Verify that the input image exists
        if (!File.Exists(inputImagePath))
        {
            Console.WriteLine($"Input file not found: {inputImagePath}");
            return;
        }

        // Specify the barcode symbology to decode (Code93)
        BaseDecodeType decodeType = DecodeType.Code93;

        // Initialize the barcode reader for the specified image and decode type
        using (BarCodeReader reader = new BarCodeReader(inputImagePath, decodeType))
        {
            // Disable checksum validation as the barcode was generated with default settings
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Off;

            // Perform the decoding operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Handle case where no barcode was detected
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Write each decoded barcode text to the output file
            using (StreamWriter writer = new StreamWriter(outputTextPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine(result.CodeText);
                    Console.WriteLine($"Decoded: {result.CodeText}");
                }
            }

            // Inform the user that the data has been saved
            Console.WriteLine($"Decoded data saved to: {outputTextPath}");
        }
    }
}