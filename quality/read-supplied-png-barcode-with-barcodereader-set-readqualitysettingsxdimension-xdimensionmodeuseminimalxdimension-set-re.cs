// Title: Read PNG barcode with low-quality settings and write results to a text file
// Description: Demonstrates using Aspose.BarCode's BarCodeReader to decode a PNG barcode, configure minimal X-dimension and low-quality mode, and export the decoded information to a plain text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to work with the BarCodeReader, BarCodeResult, and QualitySettings classes. Typical scenarios include batch processing of scanned images, optimizing performance for low-quality scans, and extracting barcode data for downstream processing. Developers often need to adjust X-dimension handling and quality settings to balance speed and accuracy.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension, set read.QualitySettings.MinimalXDimension = 1, read.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low, call ReadBarCodes(), save results to output.txt.
// Tags: barcode, reading, png, low-quality, minimal-x-dimension, aspose.barcode, output-text

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a PNG barcode using Aspose.BarCode, applies low-quality
/// settings with minimal X-dimension, and writes the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input PNG file and output text file paths.
        string inputPath = "barcode.png";
        string outputPath = "output.txt";

        // Verify that the input file exists before attempting to read.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize BarCodeReader to decode all supported barcode types from the image.
        using (var reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
        {
            // Configure quality settings: use minimal X-dimension, set minimal value, and lower overall quality for faster processing.
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            reader.QualitySettings.MinimalXDimension = 1f;
            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low;

            // Perform the barcode reading operation.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded barcode's type and text to the output file.
            using (var writer = new StreamWriter(outputPath, false))
            {
                foreach (var result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }
        }

        // Inform the user that the results have been saved.
        Console.WriteLine($"Results written to {outputPath}");
    }
}