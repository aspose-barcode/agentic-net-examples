// Title: Decode all supported barcodes from a PNG with multithreaded settings and save results
// Description: The example reads a PNG image, decodes any barcode types using Aspose.BarCode's BarCodeReader with all supported decode types, and writes the decoded text to a file.
// Category-Description: This sample belongs to the Aspose.BarCode barcode recognition category, demonstrating how to configure processor settings for multithreaded decoding, use BarCodeReader with DecodeType.AllSupportedTypes, and handle output. Developers often need to process images containing unknown barcode symbologies efficiently, adjusting thread usage for performance. The key API classes shown are BarCodeReader, BarCodeResult, and ProcessorSettings, which are commonly used for high‑throughput barcode scanning scenarios.
// Prompt: Read a supplied PNG using DecodeType.AllSupportedTypes and BarCodeReader.ProcessorSettings (UseAllCores=false, UseOnlyThisCoresCount=2, MaxAdditionalAllowedThreads=5); save decoded text to a local file.
// Tags: barcode, decode, multithreading, file output, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a PNG image, decoding all supported barcode types with custom
/// multithreaded processor settings, and writing the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Configures processor settings, reads barcodes,
    /// and saves the decoded text.
    /// </summary>
    static void Main()
    {
        // Paths for input image and output text file
        string inputPath = "input.png";
        string outputPath = "decoded.txt";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Configure multithreaded processing settings for the barcode reader
        BarCodeReader.ProcessorSettings.UseAllCores = false;               // Do not use all CPU cores
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 2;         // Limit to 2 specific cores
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 5; // Allow up to 5 extra threads

        // Initialize the reader to decode any supported barcode type from the image
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
        {
            // Perform the barcode detection
            BarCodeResult[] results = reader.ReadBarCodes();

            // Handle case where no barcodes are found
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcodes detected.");
                return;
            }

            // Write each decoded barcode text to the output file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine(result.CodeText);
                }
            }

            Console.WriteLine($"Decoded {results.Length} barcode(s). Output saved to {outputPath}");
        }
    }
}