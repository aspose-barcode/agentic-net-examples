// Title: Decode Postal Barcodes from PNG and Save Results to Text File
// Description: This example reads a PNG image, decodes postal barcode symbologies using Aspose.BarCode, and writes the extracted code texts to a local text file.
// Category-Description: Demonstrates barcode recognition with Aspose.BarCode, focusing on postal symbologies. It showcases the BarCodeReader class, DecodeType selection (via reflection for PostalTypes), and multithreaded processing using BarCodeReader.ProcessorSettings. Typical scenarios include automated mail sorting, address verification, and bulk barcode extraction where developers need fast, reliable decoding of postal codes.
// Prompt: Read a supplied PNG using DecodeType.PostalTypes and BarCodeReader.ProcessorSettings (UseAllCores=true); save decoded text to a local file.
// Tags: barcode, postal, decode, png, text file, aspose.barcode, barcodereader, multithreading

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a PNG image, decoding postal barcodes, and saving the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional input and output file paths, decodes postal barcodes using all CPU cores, and writes the decoded texts.
    /// </summary>
    /// <param name="args">[0] optional input PNG path, [1] optional output text file path.</param>
    static void Main(string[] args)
    {
        // Determine input PNG path (default: "input.png") and output text file path (default: "decoded.txt")
        string inputPath = args.Length > 0 ? args[0] : "input.png";
        string outputPath = args.Length > 1 ? args[1] : "decoded.txt";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Resolve DecodeType.PostalTypes via reflection to maintain compatibility with different library versions
        var field = typeof(DecodeType).GetField("PostalTypes");
        if (field == null)
        {
            Console.WriteLine("DecodeType.PostalTypes is not available in this Aspose.BarCode version.");
            return;
        }

        BaseDecodeType decodeType = field.GetValue(null) as BaseDecodeType;
        if (decodeType == null)
        {
            Console.WriteLine("Failed to obtain DecodeType.PostalTypes value.");
            return;
        }

        // Enable multithreaded processing using all available CPU cores
        BarCodeReader.ProcessorSettings.UseAllCores = true;

        try
        {
            // Initialize the barcode reader with the image path and the resolved decode type
            using (BarCodeReader reader = new BarCodeReader(inputPath, decodeType))
            {
                // Perform barcode detection and decoding
                BarCodeResult[] results = reader.ReadBarCodes();

                if (results != null && results.Length > 0)
                {
                    // Extract the decoded text from each result
                    string[] texts = new string[results.Length];
                    for (int i = 0; i < results.Length; i++)
                    {
                        texts[i] = results[i].CodeText;
                    }

                    // Write all decoded texts to the output file
                    File.WriteAllLines(outputPath, texts);
                    Console.WriteLine($"Decoded {results.Length} barcode(s). Output written to {outputPath}");
                }
                else
                {
                    // No barcodes found – create an empty output file for consistency
                    File.WriteAllText(outputPath, string.Empty);
                    Console.WriteLine("No barcodes detected. Empty output file created.");
                }
            }
        }
        catch (ArgumentException ex)
        {
            // Handle errors related to loading the image (e.g., unsupported format)
            Console.WriteLine($"Error loading image: {ex.Message}");
        }
        catch (Exception ex)
        {
            // Catch-all for any unexpected exceptions
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}