// Title: Retrieve and Save All Barcode Decode Type Names
// Description: This example shows how to fetch the complete list of barcode decode type names supported by Aspose.BarCode and write them to a text file for reference or further processing.
// Category-Description: Part of the Aspose.BarCode recognition examples, this snippet demonstrates using the DecodeType class to enumerate supported symbologies. Typical scenarios include generating documentation, validating supported formats, or configuring dynamic decoding logic. Developers working with barcode scanning often need to programmatically access the list of available decode types, and this example provides a concise pattern for doing so.
// Prompt: Retrieve all decode type names via DecodeType.GetNames(), and save list to decode_names.txt.
// Tags: barcode symbology, decode types, file output, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates retrieving all supported barcode decode type names using Aspose.BarCode
/// and saving them to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Retrieves decode type names and writes them to "decode_names.txt".
    /// </summary>
    static void Main()
    {
        try
        {
            // Retrieve all decode type names supported by Aspose.BarCode.
            string[] decodeNames = DecodeType.GetNames();

            // Determine the full path for the output file in the current working directory.
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "decode_names.txt");

            // Write each decode type name as a separate line in the output file.
            File.WriteAllLines(outputPath, decodeNames);

            // Inform the user where the file has been saved.
            Console.WriteLine($"Decode type names saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during the process.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}