// Title: Read barcodes from PNG and write results to text file
// Description: Demonstrates how to use Aspose.BarCode to read all supported barcode types from a PNG image, extract each barcode’s type and text, and save the combined information to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category. It shows how to employ the BarCodeReader class with DecodeType.AllSupportedTypes to detect multiple symbologies in an image, iterate over BarCodeResult objects, and retrieve CodeTypeName and CodeText. Developers often need to batch‑process scanned images, extract encoded data, and store it for downstream processing; this snippet illustrates the typical workflow and required API calls.
// Prompt: Read barcodes from a PNG, retrieve CodeText, prepend each with its CodeTypeName, and save the combined lines to a file.
// Tags: barcode, symbology, read, png, text file, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program that reads barcodes from an image and writes decoded data to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional input and output file paths, reads all supported barcodes,
    /// and writes each as "CodeTypeName:CodeText" to the output file.
    /// </summary>
    /// <param name="args">Optional arguments: [0] input image path, [1] output text file path.</param>
    static void Main(string[] args)
    {
        // Determine input and output paths, using defaults if not supplied.
        string inputPath = args.Length > 0 ? args[0] : "barcode.png";
        string outputPath = args.Length > 1 ? args[1] : "result.txt";

        // Verify that the input image exists before attempting to read.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Collect decoded lines in a list for later writing.
        List<string> lines = new List<string>();

        // Use BarCodeReader to scan the image for all supported barcode types.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
        {
            // Iterate through each detected barcode result.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Format as "CodeTypeName:CodeText" and add to the collection.
                string line = $"{result.CodeTypeName}:{result.CodeText}";
                lines.Add(line);
            }
        }

        // Attempt to write all decoded lines to the specified output file.
        try
        {
            File.WriteAllLines(outputPath, lines);
            Console.WriteLine($"Decoded data written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}