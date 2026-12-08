// Title: Decode a barcode image using HighPerformance preset and save results
// Description: Demonstrates loading a barcode image, applying the HighPerformance quality preset, decoding all supported symbologies, and writing the results to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the BarCodeReader class with QualitySettings. It illustrates typical use cases such as batch decoding, performance‑optimized scanning, and exporting decoded data for further processing. Developers often need to quickly read multiple barcode types from images and store results in a structured format.
// Prompt: Load a barcode image, apply HighPerformance preset, decode, and save results to a text file.
// Tags: barcode, decoding, highperformance, textfile, aspose.barcode, barcodereader, qualitysettings

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates loading a barcode image, applying a high‑performance preset, decoding all supported barcode types, and writing the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs the barcode reading and result export.
    /// </summary>
    static void Main()
    {
        // Define input image path and output text file path
        string imagePath = "barcode.png";
        string outputPath = "decode_results.txt";

        // Verify that the barcode image exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        try
        {
            // Initialize BarCodeReader for the image, supporting all barcode types
            using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
            {
                // Apply the HighPerformance quality preset to speed up decoding
                reader.QualitySettings = QualitySettings.HighPerformance;

                // Perform the barcode reading operation
                BarCodeResult[] results = reader.ReadBarCodes();

                // Write decoding results to the specified text file
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    writer.WriteLine($"Barcodes read: {results.Length}");
                    foreach (BarCodeResult result in reader.FoundBarCodes)
                    {
                        writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                    }
                }
            }

            Console.WriteLine($"Decoding completed. Results saved to {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors encountered during processing
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}