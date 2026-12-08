// Title: Read QR Code with Extended Encoding and Save Text to File
// Description: Demonstrates how to read a QR code image using Aspose.BarCode's BarCodeReader with DetectEncoding enabled, then write the decoded text to a plain text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading category, showcasing the use of BarCodeReader and BarcodeSettings to decode QR symbology, especially when extended character encoding is present. Typical use cases include extracting embedded data from QR images and persisting it for further processing. Developers often need to enable DetectEncoding to correctly interpret Unicode or other encoded content.
// Prompt: Read the QR extended PNG from a supplied local file with BarCodeReader, enable DetectEncoding, write decoded text to extended.txt.
// Tags: qr, barcode-reader, decode, text-output, aspose.barcode, aspose.barcode.recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a QR code image with extended encoding,
/// decodes its text, and writes the result to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">
    /// Optional command‑line arguments. The first argument, if provided,
    /// specifies the path to the input PNG file; otherwise "qr_extended.png" is used.
    /// </param>
    static void Main(string[] args)
    {
        // Determine input file path (use argument if supplied, else default).
        string inputPath = args.Length > 0 ? args[0] : "qr_extended.png";
        // Define output text file path.
        string outputPath = "extended.txt";

        // Verify that the input file exists before attempting to read.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize BarCodeReader for QR symbology on the specified image.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.QR))
        {
            // Enable automatic detection of character encoding (e.g., UTF‑8).
            reader.BarcodeSettings.DetectEncoding = true;

            // Perform the barcode detection and decoding.
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were found, inform the user and exit.
            if (results.Length == 0)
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

            // Notify the user that the operation completed successfully.
            Console.WriteLine($"Decoded text written to {outputPath}");
        }
    }
}