// Title: Read GS1 QR Code from PNG and save decoded data to text file
// Description: Demonstrates using Aspose.BarCode's BarCodeReader to decode a GS1 QR code image, enabling automatic encoding detection, and writing the extracted GS1 data to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading category, focusing on GS1 QR symbology. It showcases the BarCodeReader class with DecodeType.GS1QR, the BarcodeSettings.DetectEncoding property, and typical file I/O for output. Developers often need to extract GS1 data from scanned images for inventory, logistics, or compliance workflows, and this snippet provides a concise pattern for such tasks.
// Prompt: Read the GS1 QR PNG from a supplied local file with BarCodeReader, enable DetectEncoding, write decoded GS1 data to gs1_72_true.txt.
// Tags: gs1qr, barcode reading, encoding detection, text output, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program to read a GS1 QR code image, detect encoding, and write decoded data to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional input file path argument, decodes GS1 QR code, and writes results.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the input PNG path.</param>
    static void Main(string[] args)
    {
        // Determine input file path; default to "gs1_qr.png" if not provided
        string inputPath = args.Length > 0 ? args[0] : "gs1_qr.png";
        // Define output text file path
        string outputPath = "gs1_72_true.txt";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Initialize BarCodeReader for GS1 QR decoding
            using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.GS1QR))
            {
                // Enable automatic detection of character encoding
                reader.BarcodeSettings.DetectEncoding = true;

                // Open StreamWriter to create/overwrite the output file
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    // Iterate through all detected barcodes (typically one)
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        // Write the decoded GS1 data to the file
                        writer.WriteLine(result.CodeText);
                    }
                }
            }

            Console.WriteLine($"Decoded GS1 data written to {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors that occur during reading or writing
            Console.WriteLine($"Error during processing: {ex.Message}");
        }
    }
}