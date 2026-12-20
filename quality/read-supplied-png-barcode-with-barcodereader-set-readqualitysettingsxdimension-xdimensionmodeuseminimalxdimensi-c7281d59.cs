// Title: Read PNG barcode with Aspose.BarCode and save results to a text file
// Description: Demonstrates how to use Aspose.BarCode's BarCodeReader to decode a PNG barcode image, configure quality settings for optimal detection, and write the decoded information to an output text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the use of BarCodeReader, DecodeType, and QualitySettings classes. Typical scenarios include batch processing of scanned barcodes, adjusting detection parameters for low-quality images, and exporting results for further analysis. Developers often need to fine‑tune X‑dimension and quality modes to improve read accuracy across diverse symbologies.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension, set read.QualitySettings.MinimalXDimension = 1, read.QualitySettings.BarcodeQuality = BarcodeQualityMode.Normal, call ReadBarCodes(), save results to output.txt.
// Tags: barcode, reading, png, output, text, aspose.barcode, barcodereader, qualitysettings, decode

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a barcode from a PNG image using Aspose.BarCode,
/// configures quality settings for optimal detection, and writes the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input image path and output text file path
        string inputPath = "barcode.png";
        string outputPath = "output.txt";

        // Verify that the input file exists before attempting to read
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file '{inputPath}' not found.");
            return;
        }

        // Initialize BarCodeReader for all supported barcode types
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
        {
            // Configure quality settings:
            // - Use minimal X-dimension mode to improve detection of small bars
            // - Set the minimal X-dimension value to 1 (unit depends on image resolution)
            // - Use normal barcode quality for a balanced trade‑off between speed and accuracy
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            reader.QualitySettings.MinimalXDimension = 1f;
            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.Normal;

            // Perform barcode detection and retrieve all results
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each detected barcode's type and text to the output file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }
        }

        // Inform the user that processing is complete
        Console.WriteLine($"Reading completed. Results saved to '{outputPath}'.");
    }
}