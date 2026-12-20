// Title: Decode barcodes from PNG using multi‑core settings and save results
// Description: This example reads a PNG image, decodes all common barcode types with Aspose.BarCode, and writes the extracted text to a local file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition using BarCodeReader and ProcessorSettings. It shows how to configure multi‑core processing (disabling all cores and limiting to specific cores), decode the most common barcode symbologies, and persist the decoded text. Ideal for developers needing high‑performance batch barcode extraction in image files.
// Prompt: Read a supplied PNG using DecodeType.MostCommonTypes and BarCodeReader.ProcessorSettings (UseAllCores=false, UseOnlyThisCoresCount=2); save decoded text to a local file.
// Tags: barcode, decode, png, mostcommontypes, processorsettings, multithreading, outputfile, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that decodes barcodes from a PNG image using Aspose.BarCode
/// and writes the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Input PNG file containing barcodes
        string inputPath = "sample.png";

        // Output text file where decoded barcode values will be saved
        string outputPath = "decoded.txt";

        // Verify that the input image exists before attempting to read it
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Configure processor settings to use a specific number of CPU cores
        BarCodeReader.ProcessorSettings.UseAllCores = false;          // Disable automatic core selection
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 2;    // Limit processing to two cores

        // Create a BarCodeReader for the input image, targeting the most common barcode types
        using (var reader = new BarCodeReader(inputPath, DecodeType.MostCommonTypes))
        {
            // Perform the barcode detection and decoding
            var results = reader.ReadBarCodes();

            // Write each decoded barcode text to the output file
            using (var writer = new StreamWriter(outputPath, false))
            {
                foreach (var result in results)
                {
                    writer.WriteLine(result.CodeText);
                }
            }

            // Inform the user about the operation result
            Console.WriteLine($"Decoded {results.Length} barcode(s). Output written to {outputPath}");
        }
    }
}