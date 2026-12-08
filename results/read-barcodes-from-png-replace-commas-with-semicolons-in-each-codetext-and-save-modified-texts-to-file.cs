// Title: Read barcodes from PNG, replace commas with semicolons, and save results
// Description: Demonstrates how to load a PNG image, decode all supported barcode types, modify each decoded text by swapping commas for semicolons, and write the updated strings to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with DecodeType.AllSupportedTypes to extract CodeText from multiple symbologies. Typical scenarios include batch processing of scanned images, data cleansing, and exporting barcode data for downstream systems. Developers often need to read, transform, and persist barcode information using classes such as BarCodeReader, BarCodeResult, and standard .NET I/O utilities.
// Prompt: Read barcodes from a PNG, replace commas with semicolons in each CodeText, and save the modified texts to a file.
// Tags: barcode, png, read, replace, commas, semicolons, textfile, aspose.barcode, barcodereader, codetext

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading barcodes from an image, modifying the decoded text, and saving the results.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional input and output file paths, decodes all supported barcodes,
    /// replaces commas with semicolons in each CodeText, and writes the modified texts to a file.
    /// </summary>
    static void Main(string[] args)
    {
        // Determine input and output file paths from command‑line arguments or use defaults.
        string inputPath = args.Length > 0 ? args[0] : "barcode.png";
        string outputPath = args.Length > 1 ? args[1] : "barcodes.txt";

        // Verify that the input PNG file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Prepare a list to hold the modified barcode texts.
        var modifiedTexts = new List<string>();

        // Use the most permissive decode type to capture any supported barcode symbology.
        BaseDecodeType decodeType = DecodeType.AllSupportedTypes;

        // Open the image with BarCodeReader and iterate over all detected barcodes.
        using (var reader = new BarCodeReader(inputPath, decodeType))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Ensure the barcode contains text before processing.
                if (result.CodeText != null)
                {
                    // Replace commas with semicolons as required.
                    string modified = result.CodeText.Replace(",", ";");
                    modifiedTexts.Add(modified);
                }
            }
        }

        // Write all modified texts to the specified output file, one per line.
        File.WriteAllLines(outputPath, modifiedTexts);
        Console.WriteLine($"Modified barcode texts saved to {outputPath}");
    }
}