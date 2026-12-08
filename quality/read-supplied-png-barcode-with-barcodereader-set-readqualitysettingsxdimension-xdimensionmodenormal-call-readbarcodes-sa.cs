// Title: Read PNG barcode and save results to text file
// Description: Demonstrates using Aspose.BarCode's BarCodeReader to decode all supported barcode types from a PNG image, adjusting X‑Dimension quality settings, and writing the decoded values to an output text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to configure QualitySettings (XDimensionMode) and use BarCodeReader to process images. Typical use cases include batch scanning of product barcodes, validating printed codes, and extracting data for downstream processing. Developers often need to adjust recognition parameters and export results in a simple format such as plain text.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.XDimension = XDimensionMode.Normal, call ReadBarCodes(), save results to output.txt.
// Tags: barcode, read, png, output.txt, aspose.barcode, qualitysettings, xdimension, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading barcodes from a PNG image using Aspose.BarCode and writing results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Reads barcodes, configures XDimension, and saves results.
    /// </summary>
    static void Main()
    {
        // Define input image and output text file paths
        string imagePath = "barcode.png";
        string outputPath = "output.txt";

        // Verify that the input image exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        try
        {
            // Initialize BarCodeReader for the image, allowing all supported barcode types
            using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
            {
                // Set X‑Dimension quality setting to Normal for optimal recognition
                reader.QualitySettings.XDimension = XDimensionMode.Normal;

                // Perform barcode detection and retrieve all results
                BarCodeResult[] results = reader.ReadBarCodes();

                // Write each barcode's type and decoded text to the output file
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    foreach (BarCodeResult result in results)
                    {
                        writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                    }
                }

                // Inform the user about the number of barcodes read and the output location
                Console.WriteLine($"Read {results.Length} barcode(s). Results saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors encountered during processing
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}