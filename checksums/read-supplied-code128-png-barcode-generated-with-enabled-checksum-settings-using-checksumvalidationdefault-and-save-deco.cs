// Title: Decode Code128 PNG barcode with checksum validation and save result to text file
// Description: Demonstrates how to read a Code128 barcode image using Aspose.BarCode, apply default checksum validation, and write the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with DecodeType.Code128 and BarcodeSettings.ChecksumValidation. Typical scenarios include extracting data from scanned product labels or inventory tags, where developers need to validate checksums and persist decoded information. The snippet shows common API classes such as BarCodeReader, BarCodeResult, and file I/O handling, useful for batch processing pipelines.
// Prompt: Read a supplied Code128 PNG barcode generated with enabled checksum settings using ChecksumValidation.Default, and save decoded data to a text file.
// Tags: code128, barcode, decoding, checksumvalidation, aspose.barcode, file-output, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a Code128 barcode from a PNG file,
/// validates its checksum using the default settings, and writes the decoded text to a .txt file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Accepts an optional command‑line argument specifying the input image path.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the barcode image path.</param>
    static void Main(string[] args)
    {
        // Determine the input file path: use the first argument if provided, otherwise default to "barcode.png".
        string inputPath = args.Length > 0 ? args[0] : "barcode.png";

        // Verify that the input file exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Build the output file path in the same directory as the input image.
        string outputPath = Path.Combine(Path.GetDirectoryName(inputPath) ?? "", "decoded.txt");

        try
        {
            // Initialize the barcode reader for Code128 symbology.
            using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.Code128))
            {
                // Enable default checksum validation as required by the example.
                reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;

                // Attempt to read all barcodes present in the image.
                BarCodeResult[] results = reader.ReadBarCodes();

                // If no barcodes were detected, inform the user and exit.
                if (results.Length == 0)
                {
                    Console.WriteLine("No barcode detected.");
                    return;
                }

                // Assume the first detected barcode is the target and extract its text.
                string decodedText = results[0].CodeText ?? string.Empty;

                // Write the decoded text to the output file.
                File.WriteAllText(outputPath, decodedText);
                Console.WriteLine($"Decoded text saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during the reading or file‑writing process.
            Console.WriteLine($"Error during barcode reading: {ex.Message}");
        }
    }
}