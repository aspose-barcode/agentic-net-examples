// Title: Decode 1D barcodes from PNG using multithreaded BarCodeReader
// Description: Demonstrates reading a PNG image, decoding all 1D barcode symbologies with Aspose.BarCode, and writing the extracted text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to configure the BarCodeReader processor settings for controlled multithreading, use DecodeType.Types1D to target one‑dimensional symbologies, and retrieve decoded values. Developers often need to process images in batch jobs or CI pipelines where thread usage must be limited, and this snippet shows the typical API classes (BarCodeReader, BarCodeResult, ProcessorSettings) and workflow for such scenarios.
// Prompt: Read a supplied PNG using DecodeType.Types1D and BarCodeReader.ProcessorSettings (UseAllCores=false, UseOnlyThisCoresCount=2, MaxAdditionalAllowedThreads=2); save decoded text to a local file.
// Tags: barcode, 1d, decode, png, multithreading, aspose.barcode, processorsettings, outputfile

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a PNG image, decoding all 1D barcodes with controlled multithreading,
/// and writing the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional image path argument, configures processor settings,
    /// decodes barcodes, and writes results to "decoded.txt".
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument may specify the input PNG file.</param>
    static void Main(string[] args)
    {
        // Determine input image path (use first argument or default to "sample.png")
        string imagePath = args.Length > 0 ? args[0] : "sample.png";

        // Verify that the input file exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Input file not found: {imagePath}");
            return;
        }

        // Configure multithread settings for the BarCodeReader processor
        BarCodeReader.ProcessorSettings.UseAllCores = false;               // Disable using all CPU cores
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 2;        // Limit to two specific cores
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 2; // Allow up to two extra threads

        // Set decode type to Types1D to target all one‑dimensional symbologies
        BaseDecodeType decodeType = DecodeType.Types1D;

        // Read barcodes from the image
        string[] decodedTexts;
        using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
        {
            BarCodeResult[] results = reader.ReadBarCodes();
            decodedTexts = new string[results.Length];
            for (int i = 0; i < results.Length; i++)
            {
                decodedTexts[i] = results[i].CodeText;
                Console.WriteLine($"{results[i].CodeTypeName}: {results[i].CodeText}");
            }
        }

        // Save decoded texts to a local file named "decoded.txt"
        string outputPath = "decoded.txt";
        try
        {
            File.WriteAllLines(outputPath, decodedTexts);
            Console.WriteLine($"Decoded text saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}