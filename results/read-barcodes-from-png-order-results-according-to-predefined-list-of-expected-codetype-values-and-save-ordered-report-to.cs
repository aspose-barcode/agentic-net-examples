// Title: Read and order barcodes from PNG, then generate a text report
// Description: Demonstrates how to read multiple barcodes from a PNG image, order the results based on a predefined list of expected CodeType values, and write the ordered information to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader, DecodeType, and BarCodeResult classes. Typical scenarios include batch processing of scanned images, generating ordered reports for inventory or logistics, and handling mixed symbology inputs. Developers often need to group, sort, and export barcode data efficiently.
// Prompt: Read barcodes from a PNG, order results according to a predefined list of expected CodeType values, and save the ordered report to a file.
// Tags: barcode, recognition, ordering, report, text file, aspose.barcode, decode, codetype

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program that reads barcodes from a PNG image, orders them according to a predefined list,
/// and writes a formatted report to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Performs barcode reading, ordering, and report generation.
    /// </summary>
    static void Main()
    {
        // Define the input PNG file that contains the barcodes
        string inputPath = "input.png";
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Define the output text file that will hold the ordered report
        string reportPath = "report.txt";

        // Predefined order of expected barcode types (CodeTypeName values)
        List<string> expectedOrder = new List<string>
        {
            "QR",
            "Code128",
            "Code39",
            "DataMatrix"
        };

        // Read all supported barcodes from the image using BarCodeReader
        BarCodeResult[] results;
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
        {
            results = reader.ReadBarCodes();
        }

        // Group the read results by their CodeTypeName for easier ordering
        Dictionary<string, List<BarCodeResult>> grouped = new Dictionary<string, List<BarCodeResult>>(StringComparer.OrdinalIgnoreCase);
        foreach (BarCodeResult result in results)
        {
            if (!grouped.ContainsKey(result.CodeTypeName))
                grouped[result.CodeTypeName] = new List<BarCodeResult>();
            grouped[result.CodeTypeName].Add(result);
        }

        // Build an ordered list: first add results that match the expected order,
        // then append any remaining types that were not specified.
        List<BarCodeResult> orderedResults = new List<BarCodeResult>();
        HashSet<string> addedTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // Add results in the predefined sequence
        foreach (string typeName in expectedOrder)
        {
            if (grouped.TryGetValue(typeName, out List<BarCodeResult> list))
            {
                orderedResults.AddRange(list);
                addedTypes.Add(typeName);
            }
        }

        // Append results for any other barcode types not in the predefined list
        foreach (var kvp in grouped)
        {
            if (!addedTypes.Contains(kvp.Key))
                orderedResults.AddRange(kvp.Value);
        }

        // Write the ordered barcode information to the report file
        using (StreamWriter writer = new StreamWriter(reportPath, false))
        {
            foreach (BarCodeResult res in orderedResults)
            {
                writer.WriteLine($"CodeType: {res.CodeTypeName}");
                writer.WriteLine($"CodeText: {res.CodeText}");
                writer.WriteLine();
            }
        }

        Console.WriteLine($"Report written to {reportPath}");
    }
}