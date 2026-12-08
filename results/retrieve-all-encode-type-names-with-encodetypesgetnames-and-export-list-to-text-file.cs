// Title: Export Encode Type Names to Text File
// Description: Demonstrates how to retrieve all supported barcode encode type names using Aspose.BarCode and save them to a text file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of EncodeTypes.GetNames to list available symbologies. Developers often need to enumerate supported barcode types for validation, UI population, or documentation purposes. The key API class is EncodeTypes, and the typical workflow involves retrieving names and exporting them to a desired format such as plain text.
// Prompt: Retrieve all encode type names with EncodeTypes.GetNames and export the list to a text file.
// Tags: barcode symbology, encode types, export, text file, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that retrieves all barcode encode type names and writes them to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Retrieves encode type names using EncodeTypes.GetNames and exports them to "EncodeTypes.txt".
    /// </summary>
    static void Main()
    {
        // Retrieve all supported encode type names.
        string[] names = EncodeTypes.GetNames();

        // Build the full path for the output text file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "EncodeTypes.txt");

        // Write each encode type name to the file, one per line.
        using (var writer = new StreamWriter(outputPath))
        {
            foreach (string name in names)
            {
                writer.WriteLine(name);
            }
        }

        // Inform the user where the file has been saved.
        Console.WriteLine($"Encode type names exported to: {outputPath}");
    }
}