// Title: Read GS1 Code128 barcode with checksum validation and export decoded data
// Description: Demonstrates how to load a PNG image containing a GS1 Code128 barcode, configure checksum validation, decode the barcode, and write the extracted text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the use of BarCodeReader with DecodeType.Code128, BarcodeSettings.ChecksumValidation, and result processing. Developers often need to read barcodes from images, handle checksum validation, and persist decoded values for further processing or reporting.
// Prompt: Read a supplied GS1 Code128 PNG barcode generated with enabled checksum settings using ChecksumValidation.Default, and save decoded data to a text file.
// Tags: code128, gs1, checksum, barcode, decoding, text file, aspose.barcode, barcodereader, barcoderecognition

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a GS1 Code128 barcode from an image file, applying checksum validation,
/// and writing the decoded text to an output file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Accepts optional input and output file paths,
    /// decodes the barcode, and saves the result.
    /// </summary>
    /// <param name="args">Command‑line arguments: [0] – input image path, [1] – output text file path.</param>
    static void Main(string[] args)
    {
        // Determine input and output file paths, using defaults if not supplied.
        string inputPath = args.Length > 0 ? args[0] : "barcode.png";
        string outputPath = args.Length > 1 ? args[1] : "decoded.txt";

        // Verify that the input image exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Collect decoded barcode texts.
        List<string> decodedTexts = new List<string>();

        // Initialize the barcode reader for Code128 symbology.
        using (var reader = new BarCodeReader(inputPath, DecodeType.Code128))
        {
            // Enable default checksum validation as required for GS1 Code128.
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;

            // Iterate through all detected barcodes in the image.
            foreach (var result in reader.ReadBarCodes())
            {
                // Add non‑empty decoded text to the result list.
                if (!string.IsNullOrEmpty(result.CodeText))
                {
                    decodedTexts.Add(result.CodeText);
                }
            }
        }

        // Attempt to write the decoded texts to the specified output file.
        try
        {
            File.WriteAllLines(outputPath, decodedTexts);
            Console.WriteLine($"Decoded {decodedTexts.Count} barcode(s). Output saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}