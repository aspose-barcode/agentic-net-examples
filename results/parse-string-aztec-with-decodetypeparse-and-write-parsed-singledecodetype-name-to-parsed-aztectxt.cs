// Title: Parse Aztec decode type and write result to file
// Description: Demonstrates parsing a barcode decode type string using Aspose.BarCode and saving the resulting enum name to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use the DecodeType.Parse method to convert a string representation of a barcode symbology into a SingleDecodeType enum. Typical use cases include validating user input, configuring barcode processing pipelines, or persisting configuration. Developers working with barcode decoding often need to map textual identifiers to strongly‑typed enums for reliable code.
// Prompt: Parse string "Aztec" with DecodeType.Parse, and write parsed SingleDecodeType name to parsed_aztec.txt.
// Tags: barcode, decode, parse, aztec, aspose.barcode, file-output, enum

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates parsing a barcode decode type string and writing the result to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses "Aztec" into a SingleDecodeType and writes its name to parsed_aztec.txt.
    /// </summary>
    static void Main()
    {
        // Input string representing the barcode symbology to parse.
        const string input = "Aztec";

        // Attempt to parse the input string into a SingleDecodeType enum value.
        if (DecodeType.Parse(input, out SingleDecodeType parsed))
        {
            // Define the output file path.
            const string outputFile = "parsed_aztec.txt";

            // Write the enum name (as string) to the output file.
            File.WriteAllText(outputFile, parsed.ToString());
        }
        else
        {
            // Inform the user if parsing fails.
            Console.WriteLine($"Failed to parse decode type: {input}");
        }
    }
}