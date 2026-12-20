// Title: Read PNG barcode with low-quality settings and save results to text file
// Description: Demonstrates how to read a PNG image containing a barcode using Aspose.BarCode's BarCodeReader, configure low-quality settings, and write the decoded values to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader, QualitySettings, and DecodeType to process images. Typical use cases include batch scanning of low‑resolution barcodes or optimizing performance by lowering quality settings. Developers often need to adjust XDimension and BarcodeQuality to balance speed and accuracy, then export results for further processing.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.XDimension = XDimensionMode.Small, set read.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low, call ReadBarCodes(), save results to output.txt.
// Tags: barcode, png, read, low quality, xdimension, barcodequality, aspose.barcode, barcodereader, output txt

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a barcode from a PNG file using low-quality settings
/// and writes the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input image path and output text file path
        string imagePath = "barcode.png";
        string outputPath = "output.txt";

        // Verify that the input file exists before attempting to read
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Input file not found: {imagePath}");
            return;
        }

        try
        {
            // Initialize BarCodeReader for all supported barcode types
            using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
            {
                // Configure quality settings for faster, low‑quality scanning
                reader.QualitySettings.XDimension = XDimensionMode.Small;
                reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low;

                // Perform the barcode reading operation
                BarCodeResult[] results = reader.ReadBarCodes();

                // Write each decoded barcode result to the output file
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    foreach (BarCodeResult result in results)
                    {
                        writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                    }
                }

                // Inform the user about the number of barcodes read and the output location
                Console.WriteLine($"Read {results.Length} barcode(s). Results saved to {outputPath}.");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.WriteLine($"Error processing barcode: {ex.Message}");
        }
    }
}