// Title: Decode all supported barcodes from a PNG using multithreaded processing and save results to a text file
// Description: The example reads a PNG image, decodes any barcodes it contains using Aspose.BarCode's BarCodeReader with all supported symbologies, and writes the decoded text to a local file.
// Category-Description: This sample belongs to the Aspose.BarCode barcode recognition category, demonstrating how to configure the BarCodeReader's ProcessorSettings for parallel processing, use DecodeType.AllSupportedTypes to detect any barcode symbology, and persist the extracted data. Developers often need to batch‑process images, maximize CPU utilization, and store results for downstream workflows.
// Prompt: Read a supplied PNG using DecodeType.AllSupportedTypes and BarCodeReader.ProcessorSettings (UseAllCores=true, MaxAdditionalAllowedThreads=5); save decoded text to a local file.
// Tags: barcode, decoding, png, multithreading, processorsettings, allsupportedtypes, aspose.barcode, file-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a PNG image, decoding all supported barcode types with multithreaded settings,
/// and writing the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs file validation, configures processing settings,
    /// reads barcodes, and writes results to an output file.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths
        string inputPath = "input.png";
        string outputPath = "decoded.txt";

        // Verify that the input image exists before attempting to read it
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Configure multithreaded processing: use all CPU cores and allow up to 5 extra threads
        BarCodeReader.ProcessorSettings.UseAllCores = true;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 5;

        // Initialize the barcode reader for the input image, scanning all supported barcode types
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
        {
            // Perform the barcode detection
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were found, inform the user and exit
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcodes detected.");
                return;
            }

            // Write each decoded barcode text to the output file, one per line
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    string text = result.CodeText ?? string.Empty;
                    writer.WriteLine(text);
                }
            }

            // Report the number of decoded barcodes and the location of the output file
            Console.WriteLine($"Decoded {results.Length} barcode(s). Output written to {outputPath}");
        }
    }
}