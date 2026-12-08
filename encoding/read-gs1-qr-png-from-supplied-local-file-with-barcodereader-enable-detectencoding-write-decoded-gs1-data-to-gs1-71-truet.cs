// Title: Read GS1 QR Code from PNG and export decoded data to text file
// Description: Demonstrates using Aspose.BarCode's BarCodeReader to decode a GS1 QR code image, enabling encoding detection, and saving the extracted GS1 data to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading category, focusing on GS1 QR symbology. It showcases the BarCodeReader class with DecodeType.GS1QR, configuring BarcodeSettings (DetectEncoding) to correctly interpret GS1 data. Typical use cases include extracting product information from GS1 QR codes in inventory or logistics applications, where developers need to read and persist decoded data.
// Prompt: Read the GS1 QR PNG from a supplied local file with BarCodeReader, enable DetectEncoding, write decoded GS1 data to gs1_71_true.txt.
// Tags: gs1qr, barcode reading, decode, text output, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a GS1 QR code image, enabling encoding detection, and writing the decoded data to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional input file path, decodes GS1 QR codes, and writes results to gs1_71_true.txt.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the input image path.</param>
    static void Main(string[] args)
    {
        // Determine input file path: use first argument if provided, otherwise default to "gs1qr.png"
        string inputPath = args.Length > 0 ? args[0] : "gs1qr.png";

        // Define output text file path
        string outputPath = "gs1_71_true.txt";

        // Verify that the input file exists before attempting to read
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize BarCodeReader for GS1 QR decoding
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.GS1QR))
        {
            // Enable automatic detection of character encoding for GS1 data
            reader.BarcodeSettings.DetectEncoding = true;

            // Read all barcodes found in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were detected, inform the user and exit
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Write each decoded barcode text to the output file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine(result.CodeText);
                }
            }

            // Notify the user that the operation completed successfully
            Console.WriteLine($"Decoded data written to {outputPath}");
        }
    }
}