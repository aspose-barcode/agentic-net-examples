// Title: Read Code128 PNG barcode with default checksum and save decoded text
// Description: Demonstrates how to load a Code128 PNG image, decode its barcode using Aspose.BarCode with default checksum validation, and write the extracted text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category. It shows how to use the BarCodeReader class together with DecodeType.Code128 to read barcodes from images, configure checksum validation via BarcodeSettings.ChecksumValidation, and handle multiple results. Developers working on scanning solutions often need to extract barcode data from files and persist it, making this pattern a common starting point.
// Prompt: Read a supplied Code128 PNG barcode generated with default checksum settings using ChecksumValidation.Default, and save decoded data to a text file.
// Tags: code128, barcode, decode, text file, checksumvalidation, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a Code128 barcode from a PNG image,
/// validates it using the default checksum setting, and writes the decoded
/// text to an output file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Accepts optional command‑line arguments for input and output file paths.
    /// </summary>
    /// <param name="args">
    /// args[0] – path to the input PNG image (default: "Code128.png").
    /// args[1] – path to the output text file (default: "decoded.txt").
    /// </param>
    static void Main(string[] args)
    {
        // Determine input and output file paths, using defaults when arguments are missing.
        string inputPath = args.Length > 0 ? args[0] : "Code128.png";
        string outputPath = args.Length > 1 ? args[1] : "decoded.txt";

        // Verify that the input file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Prepare a collection to hold decoded barcode texts.
        List<string> decodedTexts = new List<string>();

        // Initialize the barcode reader for Code128 symbology.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.Code128))
        {
            // Apply the default checksum validation setting.
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;

            // Iterate through all detected barcodes in the image.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Add non‑empty decoded text to the results list.
                if (!string.IsNullOrEmpty(result.CodeText))
                {
                    decodedTexts.Add(result.CodeText);
                }
            }
        }

        // If no barcodes were decoded, inform the user and exit.
        if (decodedTexts.Count == 0)
        {
            Console.WriteLine("No barcode detected or checksum validation failed.");
            return;
        }

        // Attempt to write the decoded texts to the specified output file.
        try
        {
            File.WriteAllLines(outputPath, decodedTexts);
            Console.WriteLine($"Decoded data saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}