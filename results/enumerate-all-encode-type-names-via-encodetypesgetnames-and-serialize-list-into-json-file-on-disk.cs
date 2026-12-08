// Title: Enumerate Encode Types and Save as JSON
// Description: This example retrieves all barcode encode type names supported by Aspose.BarCode, serializes them to a formatted JSON string, and writes the result to a temporary file.
// Category-Description: Demonstrates a common Aspose.BarCode operation—listing supported symbologies via the EncodeTypes class. Developers often need to discover available barcode types for dynamic generation or validation scenarios. This example shows how to obtain the names, convert them to JSON, and persist the data, illustrating typical use of the Generation API and .NET serialization utilities.
// Prompt: Enumerate all encode type names via EncodeTypes.GetNames and serialize the list into a JSON file on disk.
// Tags: barcode symbology, enumeration, json, file-output, aspose.barcode, csharp

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to enumerate all supported barcode encode type names using Aspose.BarCode
/// and serialize them to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Retrieves encode type names, serializes to JSON, and writes to a file.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Retrieve all encode type names supported by Aspose.BarCode
        string[] encodeNames = EncodeTypes.GetNames();

        // Serialize the array to a pretty‑printed JSON string
        string json = JsonSerializer.Serialize(
            encodeNames,
            new JsonSerializerOptions { WriteIndented = true });

        // Build the output file path in the system's temporary folder
        string outputPath = Path.Combine(Path.GetTempPath(), "EncodeTypes.json");

        // Write the JSON content to the file
        File.WriteAllText(outputPath, json);

        // Notify the user of the file location
        Console.WriteLine($"Encode type names have been written to: {outputPath}");
    }
}