// Title: Read PNG barcode and save decoded results to a text file
// Description: Demonstrates using Aspose.BarCode's BarCodeReader to decode a PNG barcode image, configure high‑quality reading settings, and write the extracted symbology and text to an output.txt file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to employ the BarCodeReader class with QualitySettings (XDimensionMode and BarcodeQualityMode) for improved decoding accuracy. Typical use cases include batch processing of scanned barcodes, extracting data from images in automated workflows, and generating logs for further analysis. Developers often need to adjust quality parameters to handle low‑resolution or damaged barcodes, making this pattern a common reference in barcode‑reading tutorials and code collections.
/// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.XDimension = XDimensionMode.Normal, set read.QualitySettings.BarcodeQuality = BarcodeQualityMode.High, call ReadBarCodes(), save results to output.txt.
/// Tags: barcode, read, png, qualitysettings, xdimension, barcodequality, output, txt, aspose.barcode, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a barcode from a PNG image, applies high‑quality
/// reading settings, and writes the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Accepts an optional command‑line argument specifying the input image path.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the image file path.</param>
    static void Main(string[] args)
    {
        // Determine input image path (default to "barcode.png" if not provided)
        string imagePath = args.Length > 0 ? args[0] : "barcode.png";
        // Define output text file path
        string outputPath = "output.txt";

        // Verify that the input file exists before attempting to read
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Input file not found: {imagePath}");
            return;
        }

        // Initialize BarCodeReader for all supported barcode types
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Configure quality settings for more reliable decoding
            reader.QualitySettings.XDimension = XDimensionMode.Normal;
            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.High;

            // Perform the barcode reading operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded result to the output file
            using (var writer = new StreamWriter(outputPath))
            {
                foreach (var result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }
        }

        // Inform the user that processing is complete
        Console.WriteLine($"Reading completed. Results saved to {outputPath}");
    }
}