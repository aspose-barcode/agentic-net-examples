// Title: Decode 2D barcodes from PNG using multithreaded BarCodeReader
// Description: Demonstrates reading a PNG image containing 2D barcodes with Aspose.BarCode, configuring processor threading, and saving the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to use BarCodeReader with DecodeType.Types2D and customize ProcessorSettings for controlled multithreading. Typical use cases include batch processing of scanned documents or images where developers need to limit CPU usage while extracting barcode data. The example highlights key classes such as BarCodeReader, BarCodeResult, and ProcessorSettings, which are commonly used in image-to-text barcode extraction scenarios.
// Prompt: Read a supplied PNG using DecodeType.Types2D and BarCodeReader.ProcessorSettings (UseAllCores=false, UseOnlyThisCoresCount=2, MaxAdditionalAllowedThreads=5); save decoded text to a local file.
// Tags: barcode, 2d, decode, png, aspose.barcode, processorsettings, multithreading, file-output

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading 2D barcodes from a PNG file using Aspose.BarCode,
/// configuring multithreaded processing, and writing decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Reads the barcode image, decodes all 2D barcodes,
    /// and writes the results to a text file.
    /// </summary>
    static void Main()
    {
        // Define input PNG file containing barcodes and output text file for decoded results
        string inputPath = "barcode.png";
        string outputPath = "decoded.txt";

        // Verify that the input file exists before attempting to read it
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Configure multithreaded processing settings for the BarCodeReader
        BarCodeReader.ProcessorSettings.UseAllCores = false;               // Do not use all CPU cores
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 2;        // Limit processing to 2 cores
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 5; // Allow up to 5 extra threads

        // Initialize the reader for the specified image and set it to decode 2D barcode types
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.Types2D))
        {
            // Perform the barcode reading operation; returns an array of results
            BarCodeResult[] results = reader.ReadBarCodes();

            // Aggregate all decoded texts into a single string builder
            var sb = new StringBuilder();
            foreach (BarCodeResult result in results)
            {
                sb.AppendLine(result.CodeText);
            }

            // Attempt to write the aggregated decoded text to the output file
            try
            {
                File.WriteAllText(outputPath, sb.ToString());
                Console.WriteLine($"Decoded {results.Length} barcode(s). Output written to: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write output file: {ex.Message}");
            }
        }
    }
}