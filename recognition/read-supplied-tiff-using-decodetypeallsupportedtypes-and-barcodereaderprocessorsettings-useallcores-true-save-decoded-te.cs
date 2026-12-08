// Title: Decode all barcodes from a TIFF using multithreaded Aspose.BarCode reader
// Description: Demonstrates how to read every supported barcode type from a multi-page TIFF file, enable parallel processing, and write the decoded text to a local file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with DecodeType.AllSupportedTypes and ProcessorSettings for high‑performance decoding. Developers commonly need to extract data from scanned documents or image batches, and this pattern shows how to configure multithreading, iterate results, and persist output, which is useful in batch processing pipelines.
// Prompt: Read a supplied TIFF using DecodeType.AllSupportedTypes and BarCodeReader.ProcessorSettings (UseAllCores=true); save decoded text to a local file.
// Tags: tiff, barcode, decoding, allsupportedtypes, multithreading, aspose.barcode, file-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads all supported barcodes from a TIFF file,
/// uses all CPU cores for processing, and writes the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input TIFF and output text file paths relative to the current directory.
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.tiff");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "decoded.txt");

        // Verify that the input file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Enable multithreaded barcode processing (uses all available CPU cores).
        BarCodeReader.ProcessorSettings.UseAllCores = true;

        // Create a BarCodeReader configured to decode all supported barcode types from the TIFF.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
        {
            // Perform the decoding operation and retrieve all results.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Open a StreamWriter to write the decoded text to the output file.
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                if (results != null && results.Length > 0)
                {
                    // Write each decoded barcode text on a separate line.
                    foreach (BarCodeResult result in results)
                    {
                        writer.WriteLine(result.CodeText);
                    }

                    Console.WriteLine($"Decoded {results.Length} barcode(s). Output written to {outputPath}");
                }
                else
                {
                    // No barcodes were found; write an empty file to indicate the result.
                    writer.WriteLine(string.Empty);
                    Console.WriteLine("No barcodes detected.");
                }
            }
        }
    }
}