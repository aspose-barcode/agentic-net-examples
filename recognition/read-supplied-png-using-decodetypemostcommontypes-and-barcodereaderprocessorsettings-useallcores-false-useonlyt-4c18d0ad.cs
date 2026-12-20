// Title: Decode barcodes from a PNG using single‑threaded Aspose.BarCodeReader
// Description: Demonstrates reading a PNG image, decoding all common barcode types with Aspose.BarCode, and writing the extracted text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the BarCodeReader class with DecodeType.MostCommonTypes. Typical use cases include batch processing of images to extract barcode data in a single‑threaded environment for predictable resource usage. Developers often need to configure ProcessorSettings for performance tuning and save results to text files.
// Prompt: Read a supplied PNG using DecodeType.MostCommonTypes and BarCodeReader.ProcessorSettings (UseAllCores=false, UseOnlyThisCoresCount=1, MaxAdditionalAllowedThreads=0); save decoded text to a local file.
// Tags: barcode, decoding, textfile, barcodeReader, decodeType

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program entry point for decoding barcodes from an image file and saving the results.
/// </summary>
class Program
{
    /// <summary>
    /// Reads the input PNG, decodes all common barcode types using a single‑threaded configuration,
    /// and writes each decoded text line to "decoded.txt".
    /// </summary>
    /// <param name="args">Command‑line arguments; the first argument may specify the input image path.</param>
    static void Main(string[] args)
    {
        // Determine input image path (use first argument if provided, otherwise default to "input.png")
        string inputPath = args.Length > 0 ? args[0] : "input.png";
        string outputPath = "decoded.txt";

        // Verify that the input file exists before attempting to read it
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Configure the BarCodeReader to use a single core (disable automatic core scaling)
        BarCodeReader.ProcessorSettings.UseAllCores = false;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 1;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 0;

        // Initialize the reader with the image path and request decoding of the most common barcode types
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.MostCommonTypes))
        {
            // Perform the recognition; returns an array of results (one per detected barcode)
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were found, inform the user and exit
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcodes detected.");
                return;
            }

            // Extract the decoded text from each result; preserve order of detection
            string[] texts = new string[results.Length];
            for (int i = 0; i < results.Length; i++)
            {
                texts[i] = results[i].CodeText ?? string.Empty;
                Console.WriteLine($"Detected ({results[i].CodeTypeName}): {texts[i]}");
            }

            // Write each decoded text line to the output file
            File.WriteAllLines(outputPath, texts);
            Console.WriteLine($"Decoded text saved to: {outputPath}");
        }
    }
}