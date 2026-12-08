// Title: List all supported barcode decode types and save to a text file
// Description: Demonstrates how to retrieve the static AllSupportedTypesArray from Aspose.BarCode, enumerate each decode type, and write the list to a file.
// Category-Description: This example belongs to the Aspose.BarCode decoding operations collection. It shows how to use the DecodeType class to access the AllSupportedTypesArray, a static array containing every barcode symbology that the library can recognize. Typical use cases include generating documentation of supported symbologies, validating input data, or providing user‑facing lists in applications. Developers working with barcode recognition often need to enumerate supported types, and this pattern illustrates the key API classes (DecodeType, BaseDecodeType) and file‑output techniques.
// Prompt: Retrieve the static AllSupportedTypesArray, enumerate each type, and write the list to supported_types.txt.
// Tags: barcode symbology, enumeration, file output, aspose.barcode, decode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Retrieves all supported barcode decode types from Aspose.BarCode and writes them to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Enumerates DecodeType.AllSupportedTypesArray and saves the names to "supported_types.txt".
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        try
        {
            // Retrieve the static array containing every supported decode type.
            BaseDecodeType[] allTypes = DecodeType.AllSupportedTypesArray;

            // Prepare a string array to hold the textual representation of each type.
            string[] lines = new string[allTypes.Length];
            for (int i = 0; i < allTypes.Length; i++)
            {
                lines[i] = allTypes[i].ToString();
            }

            // Determine the full path for the output file in the current working directory.
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "supported_types.txt");

            // Write all type names to the file, one per line.
            File.WriteAllLines(outputPath, lines);

            // Inform the user where the file was created.
            Console.WriteLine($"Supported types written to {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}