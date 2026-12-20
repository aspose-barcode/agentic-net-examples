// Title: Decode 1D barcodes from a PNG using limited CPU cores
// Description: Demonstrates how to read a PNG image, decode only 1‑D barcodes with Aspose.BarCode, and write the extracted text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with ProcessorSettings to control multithreading, BaseDecodeType for selective symbology decoding, and file I/O for result persistence. Developers often need to optimize recognition performance on multi‑core machines or restrict processing to specific barcode types; this snippet shows a typical pattern for such scenarios.
// Prompt: Read a supplied PNG using DecodeType.Types1D and BarCodeReader.ProcessorSettings (UseAllCores=false, UseOnlyThisCoresCount=2); save decoded text to a local file.
// Tags: barcode, 1d, decode, aspose.barcode, processorsettings, multithreading, file-output

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program that reads a PNG image, decodes 1‑D barcodes using Aspose.BarCode,
/// and writes the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional image path, configures processor settings,
    /// performs barcode recognition, and saves results.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the input PNG path.</param>
    static void Main(string[] args)
    {
        // Determine input PNG path (first argument or default)
        string inputPath = args.Length > 0 ? args[0] : "barcode.png";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Configure recognition to use a specific number of CPU cores (disable auto‑scaling)
        BarCodeReader.ProcessorSettings.UseAllCores = false;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 2;

        // Restrict decoding to 1‑D barcode symbologies
        BaseDecodeType decodeType = DecodeType.Types1D;

        var decodedTexts = new List<string>();

        // Open the image and read all barcodes that match the specified decode type
        using (BarCodeReader reader = new BarCodeReader(inputPath, decodeType))
        {
            BarCodeResult[] results = reader.ReadBarCodes();
            foreach (BarCodeResult result in results)
            {
                decodedTexts.Add(result.CodeText);
            }
        }

        // Build the output file path in the same directory as the input image
        string outputPath = Path.Combine(
            Path.GetDirectoryName(inputPath) ?? Directory.GetCurrentDirectory(),
            "decoded.txt");

        // Write each decoded text line to the output file
        File.WriteAllLines(outputPath, decodedTexts);
        Console.WriteLine($"Decoded text saved to: {outputPath}");
    }
}