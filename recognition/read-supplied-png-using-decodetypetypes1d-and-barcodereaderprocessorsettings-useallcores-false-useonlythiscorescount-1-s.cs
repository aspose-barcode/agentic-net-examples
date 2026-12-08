// Title: Decode 1D barcodes from a PNG using Aspose.BarCode with single‑core settings
// Description: Demonstrates how to read a PNG image, decode only 1D barcodes, and save the extracted text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with ProcessorSettings to control multithreading. Typical use cases include batch processing where CPU usage must be limited, extracting barcode data for downstream processing, and handling image files in automated pipelines. Developers often need to configure DecodeType, manage core utilization, and write results to storage.
// Prompt: Read a supplied PNG using DecodeType.Types1D and BarCodeReader.ProcessorSettings (UseAllCores=false, UseOnlyThisCoresCount=1); save decoded text to a local file.
// Tags: barcode, 1d, decode, aspose.barcode, processorsettings, multithreading, file-io, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program that decodes 1D barcodes from a PNG image using Aspose.BarCode and writes the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Configures processor settings, reads the image, decodes barcodes, and writes the decoded text to a file.
    /// </summary>
    static void Main()
    {
        // Paths for input image and output text file
        string inputPath = "sample.png";
        string outputPath = "decoded.txt";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Configure single‑core processing to limit CPU usage
        BarCodeReader.ProcessorSettings.UseAllCores = false;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 1;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 0;

        // Set the decode type to 1D barcodes only
        BaseDecodeType decodeType = DecodeType.Types1D;

        // Initialize the reader with the image path and decode type
        using (BarCodeReader reader = new BarCodeReader(inputPath, decodeType))
        {
            // Perform barcode detection and retrieve all results
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded barcode text to the output file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine(result.CodeText);
                }
            }

            // Inform the user about the operation outcome
            Console.WriteLine($"Decoded {results.Length} barcode(s). Output written to {outputPath}");
        }
    }
}