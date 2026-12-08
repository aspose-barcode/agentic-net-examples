// Title: Decode Code93 barcode from PNG and save result to text file
// Description: Demonstrates reading a Code93 barcode image using Aspose.BarCode, applying default checksum validation, and writing the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the BarCodeReader class for decoding 1D symbologies. Typical use cases include extracting data from scanned product labels or inventory tags. Developers often need to configure checksum validation, handle multiple results, and persist decoded information.
// Prompt: Read a supplied Code93 PNG barcode generated with default checksum settings using ChecksumValidation.Default, and save decoded data to a text file.
// Tags: code93, barcode, decoding, aspnet, aspose.barcode, checksumvalidation, file-io

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a Code93 barcode from an image file,
/// validates it using the default checksum setting, and writes the decoded
/// text to an output file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input image path and output text file path.
        string inputPath = "code93.png";
        string outputPath = "decoded.txt";

        // Verify that the input file exists before attempting to read.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Specify the barcode symbology to decode (Code93).
        BaseDecodeType decodeType = DecodeType.Code93;

        // Initialize the BarCodeReader with the image file and decode type.
        using (BarCodeReader reader = new BarCodeReader(inputPath, decodeType))
        {
            // Apply default checksum validation as required by the prompt.
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;

            // Perform the decoding operation; may return multiple results.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Check if any barcodes were detected.
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Write each decoded text line to the output file.
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine(result.CodeText);
                }
            }

            Console.WriteLine($"Decoded data saved to {outputPath}");
        }
    }
}