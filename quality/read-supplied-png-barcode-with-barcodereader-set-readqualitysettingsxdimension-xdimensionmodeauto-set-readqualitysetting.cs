// Title: Read barcode from PNG using BarCodeReader with auto XDimension and low quality settings
// Description: Demonstrates how to load a PNG image, configure quality settings for fast low‑quality barcode detection, read all supported symbologies, and write the results to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader, QualitySettings, and DecodeType to quickly extract barcode data from images. Developers often need to adjust XDimension and BarcodeQuality for performance‑critical scenarios such as batch processing or low‑resolution scans. The snippet shows typical setup, error handling, and result persistence for .NET applications.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.XDimension = XDimensionMode.Auto, set read.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low, call ReadBarCodes(), save results to output.txt.
// Tags: barcode reading png lowquality xdimension auto qualitysettings aspose.barcode result output txt

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading barcodes from a PNG image using Aspose.BarCode with specific quality settings and writing results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional image path argument, reads barcodes, and saves results.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the path to the PNG image.</param>
    static void Main(string[] args)
    {
        // Determine image path: use first argument if provided, otherwise default to "barcode.png"
        string imagePath = args.Length > 0 ? args[0] : "barcode.png";
        // Output file for barcode results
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
                // Configure quality settings for faster, low‑quality detection
                reader.QualitySettings.XDimension = XDimensionMode.Auto;
                reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low;

                // Perform the barcode reading operation
                BarCodeResult[] results = reader.ReadBarCodes();

                // Write each detected barcode's type and text to the output file
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    foreach (BarCodeResult result in results)
                    {
                        writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                    }
                }

                Console.WriteLine($"Read {results.Length} barcode(s). Results saved to {outputPath}.");
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during reading or file operations
            Console.WriteLine($"Error during barcode reading: {ex.Message}");
        }
    }
}