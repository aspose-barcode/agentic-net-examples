// Title: Read barcode from PNG with low-quality settings and save results
// Description: Demonstrates how to use Aspose.BarCode's BarCodeReader to decode all supported barcode types from a PNG image using low-quality settings, then writes the decoded information to a text file.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, showcasing the BarCodeReader class and its QualitySettings for performance tuning. Typical use cases include batch processing of images where speed is prioritized over accuracy, such as scanning low-resolution barcodes in large datasets. Developers often need to adjust BarcodeQualityMode, iterate over BarCodeResult objects, and export results for further analysis.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low, call ReadBarCodes(), save results to output.txt.
// Tags: barcode, read, png, lowquality, outputtxt, aspose.barcode, barcodereader, qualitysettings, barcoderecognition

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads barcodes from a PNG file using low-quality settings
/// and writes the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments; the first argument can specify the input PNG file path.</param>
    static void Main(string[] args)
    {
        // Determine the input image path: use the first argument if provided, otherwise default to "barcode.png".
        string inputPath = args.Length > 0 ? args[0] : "barcode.png";

        // Define the output text file path.
        string outputPath = "output.txt";

        // Verify that the input file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Create a BarCodeReader to decode all supported barcode types from the image.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
        {
            // Set the quality mode to Low to prioritize speed over detection accuracy.
            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low;

            // Perform the barcode detection and retrieve all results.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each detected barcode's type and text to the output file.
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }

            // Inform the user about the number of barcodes read and the location of the saved results.
            Console.WriteLine($"Read {results.Length} barcode(s). Results saved to {outputPath}.");
        }
    }
}