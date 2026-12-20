// Title: Decode Postal Barcodes from PNG and Save Text to File
// Description: Demonstrates how to read a PNG image containing postal barcode symbologies using Aspose.BarCode, configure multi‑core processing, and write the decoded text to a local file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with specific DecodeType settings and ProcessorSettings for performance tuning. Developers commonly need to extract postal codes or other specialized symbologies from images and persist the results, often adjusting core usage for optimal resource consumption.
// Prompt: Read a supplied PNG using DecodeType.PostalTypes and BarCodeReader.ProcessorSettings (UseAllCores=false, UseOnlyThisCoresCount=2); save decoded text to a local file.
// Tags: postal, barcode, decode, file-output, aspose.barcode, barcodereader, processorsettings

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program entry point that reads a PNG image, decodes postal barcodes, and writes the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Executes the barcode decoding workflow.
    /// </summary>
    static void Main()
    {
        // Define input image and output text file paths
        string inputPath = "input.png";
        string outputPath = "decoded.txt";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Configure processor settings: disable using all cores and limit to two specific cores
        BarCodeReader.ProcessorSettings.UseAllCores = false;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 2;

        // Set the decode type to handle all postal barcode symbologies
        BaseDecodeType decodeType = DecodeType.PostalTypes;

        // Initialize the barcode reader with the image path and decode type
        using (BarCodeReader reader = new BarCodeReader(inputPath, decodeType))
        {
            // Perform the barcode reading operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded barcode text to the output file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                if (results != null)
                {
                    foreach (BarCodeResult result in results)
                    {
                        writer.WriteLine(result.CodeText);
                    }
                }
            }

            // Inform the user about the number of decoded barcodes and the output location
            Console.WriteLine($"Decoded {results?.Length ?? 0} barcode(s). Output saved to {outputPath}");
        }
    }
}