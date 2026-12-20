// Title: Read a PNG barcode and save results to a text file
// Description: Demonstrates how to use Aspose.BarCode's BarCodeReader to decode all supported barcode types from a PNG image, configure normal quality, and write the decoded symbology and text to an output file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the BarCodeReader class with QualitySettings adjustments. Typical use cases include batch processing of scanned images, extracting barcode data for inventory or logistics, and generating reports. Developers often need to configure recognition quality, handle multiple symbologies, and export results in a consumable format.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.BarcodeQuality = BarcodeQualityMode.Normal, call ReadBarCodes(), save results to output.txt.
// Tags: barcode, read, png, output, text, aspose.barcode, barcodereader, qualitysettings

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a barcode from a PNG image using Aspose.BarCode and writing the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode detection, configures quality settings, and saves results.
    /// </summary>
    static void Main()
    {
        // Path to the input barcode image
        string imagePath = "barcode.png";
        // Path to the output text file that will contain the results
        string outputPath = "output.txt";

        // Verify that the input image exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize the BarCodeReader for all supported barcode types
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Set the recognition quality to Normal to balance speed and accuracy
            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.Normal;

            // Perform the barcode detection and retrieve all results
            BarCodeResult[] results = reader.ReadBarCodes();

            // Prepare an array of strings with "symbology:code" format for each detected barcode
            string[] lines = new string[results.Length];
            for (int i = 0; i < results.Length; i++)
            {
                lines[i] = $"{results[i].CodeTypeName}:{results[i].CodeText}";
            }

            // Write the formatted results to the output file
            File.WriteAllLines(outputPath, lines);
        }

        // Inform the user that processing is complete
        Console.WriteLine($"Recognition completed. Results saved to {outputPath}");
    }
}