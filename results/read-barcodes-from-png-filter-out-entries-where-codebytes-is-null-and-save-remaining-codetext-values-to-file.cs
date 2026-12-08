// Title: Read barcodes from PNG, filter null CodeBytes, and save CodeText to file
// Description: The example loads a PNG image, scans it for all supported barcode types, collects the textual representation of each barcode that has valid byte data, and writes the results to a text file.
// Category-Description: This Aspose.BarCode example demonstrates barcode recognition using BarCodeReader, handling DecodeType.AllSupportedTypes, and exporting results. It shows typical use cases such as batch scanning images, filtering invalid reads, and persisting decoded text. Developers working with barcode scanning, image processing, or data extraction will find these patterns useful.
// Prompt: Read barcodes from a PNG, filter out entries where CodeBytes is null, and save remaining CodeText values to a file.
// Tags: barcode reading, filter, file output, png, aspose.barcode, barcodereader, decode

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates how to read barcodes from an image, filter out invalid results,
/// and write the decoded text values to a file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Accepts optional command‑line arguments for input image path and output text file path.
    /// </summary>
    /// <param name="args">[0] – path to PNG image (default: "sample.png"); [1] – path to output file (default: "Barcodes.txt").</param>
    static void Main(string[] args)
    {
        // Determine input and output paths, using defaults when arguments are missing.
        string imagePath = args.Length > 0 ? args[0] : "sample.png";
        string outputPath = args.Length > 1 ? args[1] : "Barcodes.txt";

        // Verify that the specified image file exists before attempting to read.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Prepare a collection to hold the decoded barcode texts.
        List<string> codeTexts = new List<string>();

        // Initialize the barcode reader to process all supported barcode types.
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Iterate through each detected barcode result.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Only keep results that contain non‑null byte data.
                if (result.CodeBytes != null)
                {
                    codeTexts.Add(result.CodeText);
                }
            }
        }

        // Attempt to write the collected barcode texts to the output file.
        try
        {
            File.WriteAllLines(outputPath, codeTexts);
            Console.WriteLine($"Saved {codeTexts.Count} barcode texts to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}