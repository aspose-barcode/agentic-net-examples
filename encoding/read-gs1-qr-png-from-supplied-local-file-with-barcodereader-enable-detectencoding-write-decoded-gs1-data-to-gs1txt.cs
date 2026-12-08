// Title: Read GS1 QR Code from PNG and Export Decoded Data to Text File
// Description: Demonstrates how to use Aspose.BarCode.BarCodeReader to read a GS1 QR code image, enable automatic encoding detection, and write the decoded GS1 data to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading category. It showcases the BarCodeReader, BarCodeResult, and DecodeType classes for extracting data from GS1 QR symbols. Typical use cases include processing inventory labels, shipping manifests, or any GS1‑encoded QR codes where developers need to retrieve raw data for downstream systems. The pattern shown is common for batch processing of image files in automated workflows.
// Prompt: Read the GS1 QR PNG from a supplied local file with BarCodeReader, enable DetectEncoding, write decoded GS1 data to gs1.txt.
// Tags: gs1qr, barcode, reading, decoding, textfile, aspose.barcode, csharp

using System;
using System.IO;
using System.Text;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a GS1 QR code image, detects its encoding,
/// and writes the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional file path argument, reads the GS1 QR code,
    /// and saves the decoded data to "gs1.txt".
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the input image path.</param>
    static void Main(string[] args)
    {
        // Determine input file path: use first argument if provided, otherwise default to "gs1qr.png".
        string inputPath = args.Length > 0 ? args[0] : "gs1qr.png";

        // Verify that the input file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Define the output text file that will contain the decoded GS1 data.
        string outputPath = "gs1.txt";

        // StringBuilder will accumulate decoded strings from all detected barcodes.
        var sb = new StringBuilder();

        // Initialize BarCodeReader for GS1 QR decoding.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.GS1QR))
        {
            // Enable automatic detection of the barcode's character encoding.
            reader.BarcodeSettings.DetectEncoding = true;

            // Iterate through all barcode results found in the image.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Append each decoded text line to the StringBuilder.
                sb.AppendLine(result.CodeText);
            }
        }

        // Attempt to write the accumulated decoded data to the output file.
        try
        {
            File.WriteAllText(outputPath, sb.ToString());
            Console.WriteLine($"Decoded data written to {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any I/O errors that occur during file writing.
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}