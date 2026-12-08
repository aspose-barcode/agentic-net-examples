// Title: Read GS1 QR Code from PNG and Save Decoded Data to Text File
// Description: Demonstrates how to use Aspose.BarCode.BarCodeReader to read a GS1 QR code from a PNG file, enable encoding detection, and write the decoded GS1 data to a text file.
// Category-Description: This example is part of the Aspose.BarCode barcode reading collection, focusing on GS1 QR code decoding. It illustrates the use of BarCodeReader with DecodeType.GS1QR, configuring BarcodeSettings.DetectEncoding, and processing BarCodeResult objects. Developers often employ these APIs to extract structured GS1 data from images for inventory, logistics, and retail workflows, making it a common task in automated data capture solutions.
// Prompt: Read the GS1 QR PNG from a supplied local file with BarCodeReader, enable DetectEncoding, write decoded GS1 data to gs1_71.txt.
// Tags: gs1qr, barcode reading, decode, text output, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a GS1 QR code from a PNG file,
/// enables encoding detection, and writes the decoded GS1 data to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Accepts an optional command‑line argument specifying the input PNG file.
    /// </summary>
    /// <param name="args">Command‑line arguments.</param>
    static void Main(string[] args)
    {
        // Determine input file path (use first argument or default to "gs1qr.png").
        string inputPath = args.Length > 0 ? args[0] : "gs1qr.png";

        // Define output text file path.
        string outputPath = "gs1_71.txt";

        // Verify that the input file exists before attempting to read.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Initialize BarCodeReader for GS1 QR decoding.
            using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.GS1QR))
            {
                // Enable automatic detection of character encoding.
                reader.BarcodeSettings.DetectEncoding = true;

                // Read all barcodes found in the image.
                BarCodeResult[] results = reader.ReadBarCodes();

                // If no barcode was detected, inform the user and exit.
                if (results.Length == 0)
                {
                    Console.WriteLine("No barcode detected.");
                    return;
                }

                // Extract the decoded text from the first result.
                string decodedText = results[0].CodeText;

                // Write the decoded GS1 data to the output file.
                File.WriteAllText(outputPath, decodedText);
                Console.WriteLine($"Decoded GS1 data written to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}