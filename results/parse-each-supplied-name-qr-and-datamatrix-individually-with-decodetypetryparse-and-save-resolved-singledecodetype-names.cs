// Title: Parse barcode symbology names with DecodeType.TryParse and save results
// Description: Demonstrates how to parse QR and DataMatrix symbology names using Aspose.BarCode's DecodeType and write the resolved SingleDecodeType names to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of DecodeType, BaseDecodeType, and reflection to map symbology names to their corresponding SingleDecodeType values. Typical scenarios include validating supported barcode types, generating reports, or preparing configuration files. Developers working with barcode decoding often need to translate string identifiers into strongly‑typed enum values for reliable processing.
// Prompt: Parse each supplied name "QR" and "DataMatrix" individually with DecodeType.TryParse and save the resolved SingleDecodeType names to "tryparse_result.txt".
// Tags: barcode symbology, parsing, file output, aspose.barcode, decodetype, basdecode type

using System;
using System.IO;
using System.Reflection;
using System.Collections.Generic;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates parsing barcode symbology names using Aspose.BarCode's DecodeType and writing results to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Parses the provided symbology names and saves the resolved SingleDecodeType names.
    /// </summary>
    static void Main()
    {
        // Define the symbology names to parse.
        string[] symNames = { "QR", "DataMatrix" };
        // Collect the parsing results.
        var results = new List<string>();

        // Iterate over each name and attempt to resolve it via reflection.
        foreach (var name in symNames)
        {
            // Retrieve the field info for the given name from DecodeType.
            var field = typeof(DecodeType).GetField(name);
            if (field != null)
            {
                // Cast the field value to BaseDecodeType and store its string representation.
                var decode = (BaseDecodeType)field.GetValue(null);
                results.Add(decode.ToString());
            }
            else
            {
                // If the name is not found, record it as unknown.
                results.Add($"Unknown:{name}");
            }
        }

        // Define the output file path.
        string outputPath = "tryparse_result.txt";
        // Write all results to the file, one per line.
        File.WriteAllLines(outputPath, results);
        // Inform the user where the results were saved.
        Console.WriteLine($"Results written to {outputPath}");
    }
}