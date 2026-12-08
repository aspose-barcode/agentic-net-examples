// Title: Decode Code128 PNG barcode with checksum validation disabled
// Description: Demonstrates reading a Code128 barcode image, turning off checksum validation, and saving the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader with a specific DecodeType, configure BarcodeSettings (e.g., ChecksumValidation), and handle decoded results. Typical use cases include batch processing of barcode images where checksum validation must be adjusted, and developers often need to extract and store barcode data programmatically.
// Prompt: Read a supplied Code128 PNG barcode generated with enabled checksum settings using ChecksumValidation.Off, and save decoded data to a text file.
// Tags: code128, barcode, decoding, checksumvalidation, aspose.barcode, file-io

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a Code128 barcode image, disabling checksum validation, and writing the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Reads the barcode, disables checksum validation, and saves the result.
    /// </summary>
    static void Main()
    {
        // Path to the input barcode image (adjust if needed)
        string inputPath = "Code128.png";

        // Path where the decoded text will be saved
        string outputPath = "Decoded.txt";

        // Verify that the input file exists before attempting to read it
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Specify that we expect a Code128 barcode
        BaseDecodeType decodeType = DecodeType.Code128;

        // Create a BarCodeReader for the specified image and decode type
        using (BarCodeReader reader = new BarCodeReader(inputPath, decodeType))
        {
            // Disable checksum validation because the barcode was generated with checksum enabled
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Off;

            // Read all barcodes found in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // If a barcode was detected and contains text, write it to the output file
            if (results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText))
            {
                string decodedText = results[0].CodeText;
                File.WriteAllText(outputPath, decodedText);
                Console.WriteLine($"Decoded text saved to: {outputPath}");
            }
            else
            {
                // No barcode detected or the decoded text is empty
                Console.WriteLine("No barcode detected or decoded text is empty.");
            }
        }
    }
}