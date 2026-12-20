// Title: Decode Postal Barcodes from JPEG and Save Results to Text File
// Description: This example reads a JPEG image, decodes postal barcode symbologies using Aspose.BarCode, and writes the extracted text to a local text file.
// Category-Description: Demonstrates barcode recognition with Aspose.BarCode, focusing on postal symbologies. It showcases the use of BarCodeReader, DecodeType, and ProcessorSettings to control multi‑core processing, a common requirement when handling high‑volume image batches. Developers often need to extract barcode data from images and persist the results for downstream processing.
// Prompt: Read a supplied JPEG using DecodeType.PostalTypes and BarCodeReader.ProcessorSettings (UseAllCores=false, UseOnlyThisCoresCount=2); save decoded text to a local file.
// Tags: barcode, decoding, postal, jpeg, aspose.barcode, processorsettings, multithreading, file-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a JPEG image, decoding postal barcodes, and saving the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional image path, configures processor settings, decodes barcodes, and writes results.
    /// </summary>
    /// <param name="args">Command‑line arguments; the first argument can specify the image file path.</param>
    static void Main(string[] args)
    {
        // Determine image path (first argument or default sample)
        string imagePath = args.Length > 0 ? args[0] : "sample.jpg";

        // Verify that the image file exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Configure processor settings: disable automatic core usage and limit to two cores
        BarCodeReader.ProcessorSettings.UseAllCores = false;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 2;

        // Set the decode type to handle postal barcode symbologies
        BaseDecodeType decodeType = DecodeType.PostalTypes;

        // Initialize the barcode reader with the image and specified decode type
        using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
        {
            // Perform the barcode detection
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were found, inform the user and exit
            if (results.Length == 0)
            {
                Console.WriteLine("No barcodes detected.");
                return;
            }

            // Prepare an array to hold the decoded text for each barcode
            string[] outputLines = new string[results.Length];
            for (int i = 0; i < results.Length; i++)
            {
                outputLines[i] = results[i].CodeText;
                Console.WriteLine($"Detected ({results[i].CodeTypeName}): {results[i].CodeText}");
            }

            // Build the output file path in the same directory as the source image
            string outputPath = Path.Combine(Path.GetDirectoryName(imagePath) ?? "", "decoded.txt");

            // Write all decoded texts to the output file
            File.WriteAllLines(outputPath, outputLines);
            Console.WriteLine($"Decoded text saved to: {outputPath}");
        }
    }
}