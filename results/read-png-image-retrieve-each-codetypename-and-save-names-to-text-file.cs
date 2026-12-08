// Title: Read PNG and Export Detected Barcode Type Names to a Text File
// Description: Demonstrates how to load a PNG image, detect all barcodes within it using Aspose.BarCode, and write each barcode's CodeTypeName to a text file.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, showcasing the BarCodeReader and BarCodeResult classes for extracting barcode symbology information from images. Typical use cases include inventory scanning, document processing, and batch barcode analysis where developers need to enumerate detected barcode types. The snippet illustrates file handling, result iteration, and simple text output, common tasks for developers working with barcode detection APIs.
// Prompt: Read a PNG image, retrieve each CodeTypeName, and save the names to a text file.
// Tags: barcode symbology, read, export, text file, aspose.barcode, barcodereader, barcoderesult

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program that reads a PNG image, extracts barcode type names, and writes them to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional input and output file paths, processes the image, and saves barcode type names.
    /// </summary>
    /// <param name="args">Command‑line arguments: [0] input PNG path, [1] output text file path.</param>
    static void Main(string[] args)
    {
        // Determine input PNG path (default: "sample.png") and output text file path (default: "CodeTypeNames.txt").
        string inputPath = args.Length > 0 ? args[0] : "sample.png";
        string outputPath = args.Length > 1 ? args[1] : "CodeTypeNames.txt";

        // Verify that the input file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Collect the CodeTypeName values from each detected barcode.
        List<string> codeTypeNames = new List<string>();

        // Use BarCodeReader to scan the image for barcodes.
        using (BarCodeReader reader = new BarCodeReader(inputPath))
        {
            // Iterate through all barcode results.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Add non‑empty CodeTypeName values to the list.
                if (!string.IsNullOrEmpty(result.CodeTypeName))
                {
                    codeTypeNames.Add(result.CodeTypeName);
                }
            }
        }

        // Attempt to write the collected names to the output text file.
        try
        {
            File.WriteAllLines(outputPath, codeTypeNames);
            Console.WriteLine($"Saved {codeTypeNames.Count} barcode type name(s) to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}