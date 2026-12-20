// Title: Read PNG barcode and save results to text file
// Description: Demonstrates using Aspose.BarCode BarCodeReader to read a PNG image, configure quality settings, and write decoded values to an output file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to employ BarCodeReader, BarCodeResult, and QualitySettings for decoding various symbologies. Typical use cases include batch processing of scanned images, extracting data for inventory or logistics, and integrating barcode data into downstream systems. Developers often need to adjust X‑Dimension and quality modes to balance speed and accuracy, making this pattern a common starting point for barcode reading solutions.
/// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.XDimension = XDimensionMode.Auto, set read.QualitySettings.BarcodeQuality = BarcodeQualityMode.Normal, call ReadBarCodes(), save results to output.txt.
/// Tags: barcode, png, read, qualitysettings, xdimension, barcodequality, output, textfile, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a barcode from a PNG file, configures quality settings,
/// and writes the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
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

        // Ensure the output file is empty or created anew
        File.WriteAllText(outputPath, string.Empty);

        // Initialize BarCodeReader for all supported barcode types
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Configure quality settings: automatic X‑Dimension detection and normal quality mode
            reader.QualitySettings.XDimension = XDimensionMode.Auto;
            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.Normal;

            // Perform the barcode reading operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded result to the output file in "Type:Text" format
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }
        }

        // Inform the user that processing is complete
        Console.WriteLine($"Reading completed. Results saved to {outputPath}");
    }
}