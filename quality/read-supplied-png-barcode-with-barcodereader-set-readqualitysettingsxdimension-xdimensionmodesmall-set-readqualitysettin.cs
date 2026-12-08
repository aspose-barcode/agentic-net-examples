// Title: Read PNG barcode with low-quality settings and save results
// Description: Demonstrates using Aspose.BarCode's BarCodeReader to decode a PNG barcode with reduced XDimension and barcode quality settings, then writes the decoded symbology and text to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to configure QualitySettings (XDimensionMode and BarcodeQualityMode) for faster, low‑quality scans. It uses BarCodeReader, DecodeType, XDimensionMode, and BarcodeQualityMode classes, typical for developers needing quick barcode extraction from images where high precision is not required. The pattern is common in batch processing or CI pipelines where performance outweighs accuracy.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.XDimension = XDimensionMode.Small, set read.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low, call ReadBarCodes(), save results to output.txt.
// Tags: barcode, png, read, lowquality, xdimensionmode, barcodequalitymode, aspose.barcode, output.txt

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a barcode from a PNG file using Aspose.BarCode with low-quality settings,
/// and writing the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode reading and result output.
    /// </summary>
    static void Main()
    {
        // Define input PNG file and output text file paths
        string inputPath = "input.png";
        string outputPath = "output.txt";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize the barcode reader for all supported symbologies
        using (var reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
        {
            // Configure quality settings for faster, low‑quality scanning
            reader.QualitySettings.XDimension = XDimensionMode.Small;
            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low;

            // Perform the barcode detection
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each detected barcode's type and text to the output file
            using (var writer = new StreamWriter(outputPath, false))
            {
                foreach (var result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }
        }

        // Inform the user that the results have been saved
        Console.WriteLine($"Results written to {outputPath}");
    }
}