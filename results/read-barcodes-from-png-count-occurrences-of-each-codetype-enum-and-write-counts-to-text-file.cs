// Title: Count barcode symbology occurrences in a PNG image
// Description: Reads all barcodes from a PNG file, tallies how many times each CodeType appears, and writes the summary to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader with DecodeType.AllSupportedTypes to extract multiple symbologies from an image. Developers often need to process scanned documents, inventory sheets, or batch images to generate statistics or validate barcode distribution. Key API classes include BarCodeReader, BarCodeResult, and standard .NET collections for aggregation.
// Prompt: Read barcodes from a PNG, count occurrences of each CodeType enum, and write the counts to a text file.
// Tags: barcode symbology, read, count, text file, aspose.barcode, barcodereader, decodeall

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading barcodes from an image, counting each symbology type,
/// and writing the results to a text file.
/// </summary>
public class Program
{
    /// <summary>
    /// Entry point. Accepts optional command‑line arguments for input image and output text file.
    /// </summary>
    /// <param name="args">args[0] = input PNG path (optional), args[1] = output text file path (optional).</param>
    public static void Main(string[] args)
    {
        // Determine input and output file paths, using defaults if not provided.
        string inputPath = args.Length > 0 ? args[0] : "barcode.png";
        string outputPath = args.Length > 1 ? args[1] : "barcode_counts.txt";

        // Verify that the input image exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Dictionary to store barcode type names and their occurrence counts (case‑insensitive).
        var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        // Initialize the barcode reader to recognize all supported symbologies.
        using (var reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
        {
            // Iterate through each detected barcode in the image.
            foreach (var result in reader.ReadBarCodes())
            {
                // Resolve a readable type name; fall back to enum name or "Unknown".
                string typeName = result.CodeTypeName;
                if (string.IsNullOrEmpty(typeName))
                {
                    typeName = result.CodeType != null ? result.CodeType.ToString() : "Unknown";
                }

                // Increment the count for this barcode type.
                if (counts.ContainsKey(typeName))
                {
                    counts[typeName]++;
                }
                else
                {
                    counts[typeName] = 1;
                }
            }
        }

        // Write the aggregated counts to the specified output text file.
        using (var writer = new StreamWriter(outputPath))
        {
            foreach (var kvp in counts)
            {
                writer.WriteLine($"{kvp.Key}: {kvp.Value}");
            }
        }

        // Inform the user that the operation completed successfully.
        Console.WriteLine($"Barcode counts written to {outputPath}");
    }
}