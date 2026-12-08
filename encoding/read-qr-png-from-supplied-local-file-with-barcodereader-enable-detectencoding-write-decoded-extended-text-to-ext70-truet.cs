// Title: Read QR Code from PNG and Write Extended Text to File
// Description: Demonstrates how to read a QR code image using Aspose.BarCode's BarCodeReader, enable encoding detection, and save the decoded text to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading category, illustrating the use of BarCodeReader with QR symbology, the DetectEncoding setting, and file I/O. Developers working with barcode scanning, QR code data extraction, or needing to handle extended character sets will find this pattern useful. Typical use cases include processing scanned images, extracting embedded information, and persisting results for further processing.
// Prompt: Read the QR PNG from a supplied local file with BarCodeReader, enable DetectEncoding, write decoded extended text to ext70_true.txt.
// Tags: qr,barcode,reading,detectencoding,aspose.barcode,outputfile,csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a QR code from an image file, enables encoding detection,
/// and writes the decoded text to an output file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Accepts an optional command‑line argument specifying the input PNG file path.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the input file path.</param>
    static void Main(string[] args)
    {
        // Determine input file path (use first argument or default to "qr.png")
        string inputPath = args.Length > 0 ? args[0] : "qr.png";
        // Define output file path
        string outputPath = "ext70_true.txt";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Initialize BarCodeReader for QR symbology
            using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.QR))
            {
                // Enable detection of character encoding for extended text
                reader.BarcodeSettings.DetectEncoding = true;

                // Read all barcodes found in the image
                var results = reader.ReadBarCodes();

                // If no barcodes were detected, inform the user and exit
                if (results.Length == 0)
                {
                    Console.WriteLine("No barcode detected.");
                    return;
                }

                // Write each decoded text line to the output file
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    foreach (BarCodeResult result in results)
                    {
                        writer.WriteLine(result.CodeText);
                    }
                }

                Console.WriteLine($"Decoded text written to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}