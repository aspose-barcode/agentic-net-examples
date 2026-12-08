// Title: Retrieve and count all barcode encode type names
// Description: Demonstrates how to obtain all supported encode type names using Aspose.BarCode, count them, and persist the total to a text file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of EncodeTypes utility to query supported barcode symbologies. Developers often need to enumerate available encode types for validation, UI population, or reporting purposes. The key API class is EncodeTypes, and typical use cases involve retrieving names, counting them, and exporting results to files or logs.
// Prompt: Retrieve all encode type names with EncodeTypes.GetNames, count them, and write the total count to a text file.
// Tags: barcode symbology, enumeration, file output, aspose.barcode, encodetypes

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Program that retrieves all barcode encode type names, counts them, and writes the total count to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the program.
    /// Retrieves encode type names, counts them, writes the count to a file, and prints the result.
    /// </summary>
    static void Main()
    {
        // Retrieve all encode type names supported by Aspose.BarCode
        string[] names = EncodeTypes.GetNames();

        // Count the number of encode types
        int count = names.Length;

        // Build the full path for the output text file in the current directory
        string filePath = Path.Combine(Directory.GetCurrentDirectory(), "EncodeTypesCount.txt");

        // Write the total count to the text file
        File.WriteAllText(filePath, count.ToString());

        // Display the total count in the console
        Console.WriteLine($"Total encode types: {count}");
    }
}