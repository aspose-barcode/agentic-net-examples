// Title: Decode barcodes from a PNG using Aspose.BarCode with multithreaded settings
// Description: Demonstrates reading a PNG image, decoding all common barcode types with Aspose.BarCode, and saving the extracted text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the use of BarCodeReader with DecodeType.MostCommonTypes and ProcessorSettings for optimized multithreaded processing. Developers often need to batch‑decode images quickly, configure core usage, and persist results, making this pattern common in inventory, logistics, and document automation solutions.
// Prompt: Read a supplied PNG using DecodeType.MostCommonTypes and BarCodeReader.ProcessorSettings (UseAllCores=true, MaxAdditionalAllowedThreads=5); save decoded text to a local file.
// Tags: barcode, decode, file-io, multithreading, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a PNG image, decodes all common barcode types using Aspose.BarCode,
/// and writes the decoded text values to an output file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Accepts optional command‑line arguments: [imagePath] [outputPath].
    /// </summary>
    /// <param name="args">Command‑line arguments.</param>
    static void Main(string[] args)
    {
        // Determine input image path and output file path, using defaults if not provided.
        string imagePath = args.Length > 0 ? args[0] : "sample.png";
        string outputPath = args.Length > 1 ? args[1] : "decoded.txt";

        // Verify that the specified image file exists before proceeding.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Configure multithreaded processing to use all CPU cores and limit additional threads.
        BarCodeReader.ProcessorSettings.UseAllCores = true;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 5;

        // Collection to hold decoded barcode texts.
        List<string> decodedTexts = new List<string>();

        // Initialize the barcode reader for the image, scanning for the most common barcode types.
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.MostCommonTypes))
        {
            // Iterate through all detected barcodes and store their text values.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                decodedTexts.Add(result.CodeText);
                Console.WriteLine($"Found: {result.CodeTypeName} - {result.CodeText}");
            }
        }

        // Attempt to write the collected decoded texts to the specified output file.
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