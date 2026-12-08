// Title: Retrieve and Save Sorted Decode Type Names
// Description: Demonstrates how to obtain all barcode decode type names from Aspose.BarCode, sort them alphabetically, and write the sorted list to a text file.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, showcasing the use of the DecodeType class to enumerate supported barcode symbologies. Typical scenarios include generating documentation of available decode types, validating supported formats, or providing user-friendly lists in UI components. Developers working with barcode scanning often need to query, sort, and persist these names for configuration or reporting purposes.
// Prompt: Retrieve decode type names via DecodeType.GetNames(), sort alphabetically, and write sorted list to sorted_names.txt.
// Tags: barcode symbology, decode type, list, file output, aspose.barcode, csharp

using System;
using System.IO;
using System.Linq;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that retrieves all supported decode type names from Aspose.BarCode,
/// sorts them alphabetically, and writes the sorted list to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Retrieve all decode type names provided by the DecodeType class.
        string[] names = DecodeType.GetNames();

        // Sort the names alphabetically using an ordinal string comparer.
        string[] sorted = names.OrderBy(n => n, StringComparer.Ordinal).ToArray();

        // Determine the full path for the output file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "sorted_names.txt");

        // Write the sorted list of names to the file, one name per line.
        File.WriteAllLines(outputPath, sorted);

        // Inform the user where the file has been created.
        Console.WriteLine($"Sorted decode type names written to {outputPath}");
    }
}