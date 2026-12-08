// Title: Read and sort multiple barcodes from PNG, output Base64 strings
// Description: Demonstrates how to read all barcodes from a PNG image using Aspose.BarCode, sort them by the size of their raw CodeBytes, and write the ordered Base64 representations to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the BarCodeReader class for multi‑symbol detection, manipulation of BarCodeResult objects, and file I/O. Developers often need to extract raw barcode data, rank it, and persist it for downstream processing or verification, making this pattern useful for batch scanning, inventory audits, and data migration scenarios.
// Prompt: Read multiple barcodes from a PNG, sort the results by descending CodeBytes length, and save the ordered CodeBytes as base64 strings to a file.
// Tags: barcode, read, png, sort, base64, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads all barcodes from a PNG image, sorts them by raw data length,
/// and writes the Base64‑encoded CodeBytes to an output text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Performs barcode detection, sorting, conversion to Base64, and file output.
    /// </summary>
    static void Main()
    {
        // Determine input and output file paths relative to the current directory
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "input.png");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.txt");

        // Verify that the input PNG file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Collect all barcode detection results
        List<BarCodeResult> results = new List<BarCodeResult>();
        using (BarCodeReader reader = new BarCodeReader(inputPath))
        {
            // Iterate through each detected barcode and store the result
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                results.Add(result);
            }
        }

        // If no barcodes were detected, inform the user and exit
        if (results.Count == 0)
        {
            Console.WriteLine("No barcodes detected.");
            return;
        }

        // Sort the results by descending length of the raw CodeBytes array
        results.Sort((a, b) => b.CodeBytes.Length.CompareTo(a.CodeBytes.Length));

        // Convert each CodeBytes array to a Base64 string, preserving the sorted order
        List<string> base64Lines = results
            .Select(r => Convert.ToBase64String(r.CodeBytes))
            .ToList();

        // Write the Base64 strings to the output text file, one per line
        File.WriteAllLines(outputPath, base64Lines);

        // Notify the user of successful processing
        Console.WriteLine($"Processed {results.Count} barcodes. Output written to {outputPath}");
    }
}