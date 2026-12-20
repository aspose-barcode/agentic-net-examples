// Title: Decode Multiple Barcode Types from PNG and Save Results to Text File
// Description: Demonstrates how to read a PNG image containing one or more barcodes using Aspose.BarCode's BarCodeReader with DecodeType.AllSupportedTypes, configure multithreading, and write the decoded texts to a file.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, showcasing the use of BarCodeReader, BarCodeResult, and ProcessorSettings for batch barcode scanning. Typical scenarios include processing images with mixed symbologies, optimizing performance with custom core allocation, and persisting decoded data. Developers often need quick, reliable code to extract all supported barcode types from an image and store the results for downstream processing.
// Prompt: Read a supplied PNG using DecodeType.AllSupportedTypes and BarCodeReader.ProcessorSettings (UseAllCores=false, UseOnlyThisCoresCount=2); save decoded text to a local file.
// Tags: barcode, decode, allsupportedtypes, multithreading, file-io, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads all supported barcodes from a PNG file,
/// configures the barcode reader to use a specific number of CPU cores,
/// and writes the decoded text values to an output text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define input image path and output text file path
        string inputPath = "barcode.png";
        string outputPath = "decoded.txt";

        // Verify that the input file exists before attempting to read it
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Configure multithreading settings for barcode reading:
        // - Disable automatic use of all CPU cores
        // - Limit processing to exactly 2 cores
        BarCodeReader.ProcessorSettings.UseAllCores = false;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 2;

        // Create a BarCodeReader that attempts to decode every supported barcode type
        using (var reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
        {
            // Perform the barcode detection and retrieve all results
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded barcode text to the output file
            using (var writer = new StreamWriter(outputPath, false))
            {
                foreach (var result in results)
                {
                    writer.WriteLine(result.CodeText);
                }
            }

            // Inform the user about the operation outcome
            Console.WriteLine($"Decoded {results.Length} barcode(s). Output written to {outputPath}");
        }
    }
}