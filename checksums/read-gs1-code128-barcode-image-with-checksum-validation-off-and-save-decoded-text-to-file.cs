// Title: Read GS1 Code128 barcode with checksum validation disabled and save result
// Description: Demonstrates how to decode a GS1 Code128 barcode image using Aspose.BarCode with checksum validation turned off, then write the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader, DecodeType, and BarcodeSettings to process GS1 Code128 symbology. Typical scenarios include extracting product identifiers from images where checksum validation is not required. Developers often need to configure checksum handling, read barcode data, and persist the result for downstream processing.
// Prompt: Read a GS1 Code128 barcode image with checksum validation Off and save decoded text to a file.
// Tags: gs1code128, barcode, decode, checksumvalidation, aspose.barcode, fileoutput

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program to read a GS1 Code128 barcode image with checksum validation disabled and save the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional command‑line arguments for input image path and output text file path.
    /// </summary>
    /// <param name="args">[0] – path to barcode image (default: "gs1code128.png"); [1] – path to output text file (default: "decoded.txt").</param>
    static void Main(string[] args)
    {
        // Determine input image path and output file path, using defaults if not provided.
        string imagePath = args.Length > 0 ? args[0] : "gs1code128.png";
        string outputPath = args.Length > 1 ? args[1] : "decoded.txt";

        // Verify that the specified image file exists before attempting to read.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Specify the barcode symbology to decode (GS1 Code128).
        BaseDecodeType decodeType = DecodeType.GS1Code128;

        // Create a BarCodeReader for the image with the chosen decode type.
        using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
        {
            // Disable checksum validation as required by the example.
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Off;

            // Perform the barcode reading operation.
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were detected, inform the user and exit.
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Extract the decoded text from the first result (or empty string if null).
            string decodedText = results[0].CodeText ?? string.Empty;

            // Write the decoded text to the specified output file.
            File.WriteAllText(outputPath, decodedText);
            Console.WriteLine($"Decoded text saved to {outputPath}");
        }
    }
}