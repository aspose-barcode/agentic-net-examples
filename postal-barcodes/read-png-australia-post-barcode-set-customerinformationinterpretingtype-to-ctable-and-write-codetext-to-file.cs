// Title: Read Australia Post barcode from PNG and export CodeText to file
// Description: Demonstrates how to load a PNG image containing an Australia Post barcode, configure the reader to interpret customer information using the C‑Table format, and write the decoded CodeText values to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category. It shows how to use BarCodeReader with DecodeType.AustraliaPost, adjust BarcodeSettings for AustraliaPost, and handle multiple results. Developers working with postal barcodes often need to extract customer data, so this snippet illustrates typical setup, reading, and output steps for such scenarios.
// Prompt: Read a PNG Australia Post barcode, set CustomerInformationInterpretingType to CTable, and write CodeText to a file.
// Tags: barcode, australia post, ctable, png, read, writetext, aspose.barcode, barcode recognition

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Provides the entry point for the example that reads an Australia Post barcode
/// from a PNG file, configures customer information interpretation, and writes
/// the decoded CodeText values to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Processes command‑line arguments, reads the barcode, and outputs decoded text.
    /// </summary>
    /// <param name="args">
    /// args[0] (optional) – path to the input PNG file (default: "barcode.png").
    /// args[1] (optional) – path to the output text file (default: "code.txt").
    /// </param>
    static void Main(string[] args)
    {
        // Determine input and output file paths, using defaults if arguments are missing.
        string inputPath = args.Length > 0 ? args[0] : "barcode.png";
        string outputPath = args.Length > 1 ? args[1] : "code.txt";

        // Verify that the input PNG file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Create a BarCodeReader for Australia Post barcodes using the specified image.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AustraliaPost))
        {
            // Configure the reader to interpret customer information using the C‑Table format.
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.CTable;

            // Collect all non‑empty CodeText values from detected barcodes.
            var codeTexts = new List<string>();
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                if (!string.IsNullOrEmpty(result.CodeText))
                {
                    codeTexts.Add(result.CodeText);
                    Console.WriteLine($"Detected CodeText: {result.CodeText}");
                }
            }

            // Write the collected CodeText values to the output file, if any were found.
            if (codeTexts.Count > 0)
            {
                File.WriteAllLines(outputPath, codeTexts);
                Console.WriteLine($"CodeText written to {outputPath}");
            }
            else
            {
                Console.WriteLine("No barcode detected.");
            }
        }
    }
}