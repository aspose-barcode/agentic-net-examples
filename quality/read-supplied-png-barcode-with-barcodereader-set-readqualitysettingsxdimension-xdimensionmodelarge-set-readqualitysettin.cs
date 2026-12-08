// Title: Read PNG barcode with custom quality settings and save results
// Description: Demonstrates how to read a barcode from a PNG image using Aspose.BarCode's BarCodeReader, adjust quality settings for faster low‑quality scanning, and write the decoded values to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the BarCodeReader class with QualitySettings adjustments. Developers often need to balance scan speed and accuracy by configuring XDimensionMode and BarcodeQualityMode when processing large batches of images. Typical use cases include bulk barcode import, inventory automation, and low‑resolution image handling.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.XDimension = XDimensionMode.Large, set read.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low, call ReadBarCodes(), save results to output.txt.
// Tags: barcode reading, png, qualitysettings, lowquality, aspose.barcode, barcodereader, outputtxt

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a barcode from a PNG file using Aspose.BarCode,
/// applies custom quality settings, and writes the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Validates the input image, configures the reader, extracts barcodes,
    /// and saves the results.
    /// </summary>
    static void Main()
    {
        // Paths for the input image and output text file
        string imagePath = "barcode.png";
        string outputPath = "output.txt";

        // Ensure the PNG image exists before attempting to read
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize BarCodeReader for all supported barcode types
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Configure quality settings for faster, low‑quality scanning
            reader.QualitySettings.XDimension = XDimensionMode.Large;
            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low;

            // Perform the barcode reading operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded barcode to the output file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }

            // Inform the user of the operation outcome
            Console.WriteLine($"Read {results.Length} barcode(s). Results saved to {outputPath}.");
        }
    }
}