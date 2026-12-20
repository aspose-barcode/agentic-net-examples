// Title: Decode barcodes from a PNG using Aspose.BarCode and save results to a text file
// Description: Demonstrates reading a PNG image, decoding all common barcode types with Aspose.BarCode, and writing the extracted text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the use of BarCodeReader with DecodeType.MostCommonTypes and ProcessorSettings for multi‑core processing. Developers often need to batch‑decode images containing various symbologies and persist the results, making this pattern useful for inventory, logistics, and document processing applications.
// Prompt: Read a supplied PNG using DecodeType.MostCommonTypes and BarCodeReader.ProcessorSettings (UseAllCores=true); save decoded text to a local file.
// Tags: barcode, decoding, png, mostcommontypes, multithreading, aspose.barcode, file-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a PNG image, decodes all common barcode types,
/// and writes the decoded text to a specified output file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional command‑line arguments for input and output paths,
    /// configures multi‑core processing, performs barcode decoding, and saves results.
    /// </summary>
    /// <param name="args">
    /// args[0] – path to the input PNG file (default: "sample.png").
    /// args[1] – path to the output text file (default: "decoded.txt").
    /// </param>
    static void Main(string[] args)
    {
        // Determine input and output file paths, using defaults if not provided.
        string inputPath = args.Length > 0 ? args[0] : "sample.png";
        string outputPath = args.Length > 1 ? args[1] : "decoded.txt";

        // Verify that the input file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Enable multi‑core processing for faster barcode recognition.
        BarCodeReader.ProcessorSettings.UseAllCores = true;

        // Create a BarCodeReader configured to detect the most common barcode types.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.MostCommonTypes))
        {
            // Perform the decoding operation and retrieve all results.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded barcode text to the output file.
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine(result.CodeText);
                }
            }

            // Inform the user about the number of decoded barcodes and the output location.
            Console.WriteLine($"Decoded {results.Length} barcode(s). Output written to {outputPath}");
        }
    }
}