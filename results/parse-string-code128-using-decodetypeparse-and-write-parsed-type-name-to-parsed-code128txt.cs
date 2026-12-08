// Title: Parse DecodeType from string and write result to file
// Description: Demonstrates parsing a barcode symbology name using Aspose.BarCode's DecodeType.Parse and saving the parsed enum name to a text file.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, showcasing how to work with the DecodeType enumeration. It illustrates typical use cases such as converting a barcode symbology string into its corresponding enum value for validation or further processing. Developers often need to parse symbology names, handle parsing results, and persist outcomes using standard .NET I/O classes.
// Prompt: Parse the string "Code128" using DecodeType.Parse, and write parsed type name to parsed_code128.txt.
// Tags: barcode symbology, parsing, file output, aspose.barcode, decode type, csharp

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that parses a barcode symbology string using Aspose.BarCode's DecodeType.Parse
/// and writes the resulting enum name to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Parses the string "Code128" into a SingleDecodeType and writes the result to "parsed_code128.txt".
    /// </summary>
    static void Main()
    {
        // Input string representing the barcode symbology to parse.
        const string input = "Code128";

        // Variable to hold the parsed enum value.
        SingleDecodeType parsedType;

        // Attempt to parse the input string; 'success' indicates whether parsing succeeded.
        bool success = DecodeType.Parse(input, out parsedType);

        // Determine the text to write based on parsing outcome.
        string resultText = success ? parsedType.ToString() : "ParseFailed";

        // Output file path.
        const string outputFile = "parsed_code128.txt";

        // Write the result text to the specified file.
        File.WriteAllText(outputFile, resultText);
    }
}