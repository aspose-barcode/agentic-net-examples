// Title: Decode Code39 PNG barcode with checksum validation disabled and save to text file
// Description: Demonstrates how to read a Code39 barcode image where checksum validation is turned off, and write the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, illustrating the use of BarCodeReader, DecodeType, and ChecksumValidation to extract data from barcode images. Typical scenarios include processing scanned inventory labels or legacy barcode assets where checksum validation must be disabled. Developers often need to decode barcodes and persist the results for downstream processing or reporting.
// Prompt: Read a supplied Code39 PNG barcode generated with disabled checksum settings using ChecksumValidation.Off, and save decoded data to a text file.
// Tags: code39, barcode, decode, text file, checksumvalidation, aspose.barcode, aspose.drawing, barcoderecognition

using System;
using System.IO;
using Aspose.Drawing;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a Code39 barcode image with checksum validation turned off
/// and writes the decoded text to a specified output file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Accepts optional command‑line arguments for input image path and output text file path.
    /// </summary>
    /// <param name="args">[0] – input PNG file (default: "code39.png"); [1] – output text file (default: "decoded.txt")</param>
    static void Main(string[] args)
    {
        // Resolve input and output file paths from arguments or use defaults.
        string inputPath = args.Length > 0 ? args[0] : "code39.png";
        string outputPath = args.Length > 1 ? args[1] : "decoded.txt";

        // Verify that the input image exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Specify that we expect a Code39 barcode.
        BaseDecodeType decodeType = DecodeType.Code39;

        // Load the image into a Bitmap object.
        using (var bitmap = new Bitmap(inputPath))
        {
            // Initialize the barcode reader with the bitmap and the expected decode type.
            using (var reader = new BarCodeReader(bitmap, decodeType))
            {
                // Disable checksum validation as the barcode was generated without a checksum.
                reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Off;

                // Perform the recognition and retrieve all detected barcodes.
                BarCodeResult[] results = reader.ReadBarCodes();

                // If no barcodes were found, write an empty file and inform the user.
                if (results.Length == 0)
                {
                    Console.WriteLine("No barcode detected.");
                    File.WriteAllText(outputPath, string.Empty);
                }
                else
                {
                    // Write each decoded barcode text to the output file, one per line.
                    using (var writer = new StreamWriter(outputPath, false))
                    {
                        foreach (var result in results)
                        {
                            writer.WriteLine(result.CodeText);
                        }
                    }
                    Console.WriteLine($"Decoded data saved to {outputPath}");
                }
            }
        }
    }
}