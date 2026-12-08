// Title: Retrieve Supported Barcode Types and Write Count to File
// Description: Demonstrates how to obtain the list of all barcode symbologies supported by Aspose.BarCode, count them, and persist the count to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the use of DecodeType.AllSupportedTypesArray to enumerate supported symbologies. Developers often need to list available barcode types for validation, UI population, or documentation purposes. The key API classes involved are DecodeType and SingleDecodeType, with typical use cases including feature discovery and reporting.
// Prompt: Retrieve AllSupportedTypesArray, count total types, and write count to type_count.txt.
// Tags: barcode symbology, count, file output, aspose.barcode, decode type, enumeration

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that retrieves all supported barcode decode types,
/// counts them, and writes the total count to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Retrieves the supported decode types, counts them, and writes the count to "type_count.txt".
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Retrieve the array containing all supported decode types.
        SingleDecodeType[] allTypes = DecodeType.AllSupportedTypesArray;

        // Determine the total number of supported types, handling a possible null array.
        int count = allTypes?.Length ?? 0;

        // Define the output file path where the count will be saved.
        string outputPath = "type_count.txt";

        // Write the count as text to the specified file.
        File.WriteAllText(outputPath, count.ToString());

        // Output a confirmation message to the console.
        Console.WriteLine($"Total supported types: {count}. Count written to {outputPath}");
    }
}