// Title: Decode Code93 barcode from PNG with checksum validation and save to text file
// Description: Demonstrates reading a Code93 barcode image using Aspose.BarCode, applying default checksum validation, and writing the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to configure BarCodeReader for specific symbologies, set checksum validation, and process multiple results. Developers often need to extract data from scanned barcodes and persist it, using classes like BarCodeReader, BarCodeResult, and StreamWriter. Ideal for batch processing or automated CI pipelines.
// Prompt: Read a supplied Code93 PNG barcode generated with enabled checksum settings using ChecksumValidation.Default, and save decoded data to a text file.
// Tags: code93, barcode, decoding, checksumvalidation, aspose.barcode, file-io

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program to read a Code93 barcode image, validate checksum, and write decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads the barcode image, decodes it, and writes the result to a text file.
    /// </summary>
    static void Main()
    {
        // Paths for input image and output text file
        string inputImagePath = "code93.png";
        string outputTextPath = "decoded.txt";

        // Verify that the input image exists before proceeding
        if (!File.Exists(inputImagePath))
        {
            Console.WriteLine($"Input file not found: {inputImagePath}");
            return;
        }

        // Specify the barcode symbology to decode (Code93)
        BaseDecodeType decodeType = DecodeType.Code93;

        // Initialize the barcode reader with the image path and decode type
        using (BarCodeReader reader = new BarCodeReader(inputImagePath, decodeType))
        {
            // Apply default checksum validation as required by the example
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;

            // Perform the decoding operation; may return multiple results
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write decoded text (or an empty line) to the output file
            using (StreamWriter writer = new StreamWriter(outputTextPath, false))
            {
                if (results != null && results.Length > 0)
                {
                    foreach (BarCodeResult result in results)
                    {
                        writer.WriteLine(result.CodeText);
                    }
                }
                else
                {
                    writer.WriteLine(string.Empty);
                }
            }
        }

        // Inform the user that the operation completed successfully
        Console.WriteLine($"Decoded data saved to: {outputTextPath}");
    }
}