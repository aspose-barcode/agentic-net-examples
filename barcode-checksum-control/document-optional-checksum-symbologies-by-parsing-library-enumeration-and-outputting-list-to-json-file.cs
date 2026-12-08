// Title: List optional-checksum barcode symbologies and export to JSON
// Description: This example enumerates all barcode symbologies supported by Aspose.BarCode, identifies those where checksum is optional, and writes their names to a JSON file.
// Category-Description: Demonstrates how to work with Aspose.BarCode's EncodeTypes enumeration and BarcodeGenerator to inspect symbology properties. Typical use cases include generating documentation, building UI selectors, or validating barcode capabilities. Developers often need to parse the library's symbology list, check default checksum settings, and export the results for further processing.
// Prompt: Document optional‑checksum symbologies by parsing the library enumeration and outputting the list to a JSON file.
// Tags: barcode symbology, json, aspose.barcode, enumeration parsing, optional checksum

using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to identify barcode symbologies with optional checksum support and export them to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Scans EncodeTypes, filters optional‑checksum symbologies, and writes the result to a JSON file.
    /// </summary>
    static void Main()
    {
        // Collection to hold names of symbologies where checksum is optional.
        var optionalSymbologies = new List<string>();

        // Retrieve all public static fields from the EncodeTypes class.
        FieldInfo[] fields = typeof(EncodeTypes).GetFields(BindingFlags.Public | BindingFlags.Static);

        foreach (FieldInfo field in fields)
        {
            // Only process fields that represent a BaseEncodeType.
            if (field.FieldType != typeof(BaseEncodeType))
                continue;

            // Get the actual encode type instance.
            BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);

            // Use a generic alphanumeric sample text; most symbologies accept this format.
            string sampleText = "123456";

            try
            {
                // Create a barcode generator for the current symbology.
                using (var generator = new BarcodeGenerator(encodeType, sampleText))
                {
                    // If the default checksum setting is 'No', the checksum is optional for this symbology.
                    if (generator.Parameters.Barcode.IsChecksumEnabled == EnableChecksum.No)
                    {
                        optionalSymbologies.Add(field.Name);
                    }
                }
            }
            catch
            {
                // Some symbologies may not support the sample text; skip them.
                continue;
            }
        }

        // Serialize the list to a formatted JSON string.
        string json = JsonSerializer.Serialize(optionalSymbologies, new JsonSerializerOptions { WriteIndented = true });

        // Determine the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "optional_checksum_symbologies.json");

        // Write the JSON content to the file.
        File.WriteAllText(outputPath, json);

        // Inform the user where the file was saved.
        Console.WriteLine($"Optional checksum symbologies written to: {outputPath}");
    }
}