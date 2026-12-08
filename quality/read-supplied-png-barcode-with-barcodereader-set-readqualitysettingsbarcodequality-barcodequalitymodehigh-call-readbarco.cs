// Title: Read a PNG barcode with high-quality settings and write results to a text file
// Description: Demonstrates using Aspose.BarCode's BarCodeReader to decode all supported symbologies from a PNG image with high-quality recognition, then saves the decoded values to an output text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to configure QualitySettings for optimal decoding, use BarCodeReader with DecodeType.AllSupportedTypes, and process multiple results. Developers working on scanning solutions often need to read various barcode types from images, adjust recognition quality, and export results for further processing or logging.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.BarcodeQuality = BarcodeQualityMode.High, call ReadBarCodes(), save results to output.txt.
// Tags: barcode, png, read, highquality, aspose.barcode, barcodereader, output.txt

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program to read barcodes from a PNG image using Aspose.BarCode with high-quality settings and write results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional input file path argument, reads barcodes, and writes results.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the input image path.</param>
    static void Main(string[] args)
    {
        // Determine the input image path; default to "barcode.png" if not provided.
        string inputPath = args.Length > 0 ? args[0] : "barcode.png";

        // Define the output text file path.
        string outputPath = "output.txt";

        // Verify that the input file exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize the BarCodeReader to decode all supported barcode types from the image.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
        {
            // Configure the reader to use high-quality recognition for better accuracy.
            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.High;

            // Perform the barcode reading operation.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded barcode result to the output text file.
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }
        }

        // Inform the user that the results have been saved.
        Console.WriteLine($"Results written to {outputPath}");
    }
}