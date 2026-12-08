// Title: Decode barcode image with inverse handling and tolerant settings
// Description: Demonstrates loading a barcode image, enabling inverse image detection and allowing incorrect barcodes, then decoding and saving results to a text file.
// Category-Description: This example belongs to the Aspose.BarCode recognition series, showcasing how to use BarCodeReader with QualitySettings to handle inverted images and tolerate imperfect barcodes. Developers commonly use these APIs to process scanned documents, receipts, or images where barcode orientation or quality may vary, extracting data for further processing.
// Prompt: Load a barcode image, set InverseImage to InverseImageMode.Enabled, enable AllowIncorrectBarcodes, decode, and save results to a text file.
// Tags: barcode, decode, inverseimage, allowincorrectbarcodes, text output, aspose.barcode, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a barcode from an image file, applies tolerant
/// decoding settings, and writes the decoded values to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Paths for input image and output text file
        string imagePath = "barcode.png";
        string outputPath = "decode_results.txt";

        // Verify that the input image exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize the barcode reader for all supported barcode types
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Enable detection of inverted (negative) images
            reader.QualitySettings.InverseImage = InverseImageMode.Enabled;

            // Allow decoding of barcodes that may not fully meet specification requirements
            reader.QualitySettings.AllowIncorrectBarcodes = true;

            // Perform the decoding operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded result to the output text file
            using (var writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }

            // Inform the user of the operation outcome
            Console.WriteLine($"Decoded {results.Length} barcode(s). Results saved to {outputPath}");
        }
    }
}