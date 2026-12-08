// Title: Decode Barcode with Complex Background Handling and Save Results
// Description: Loads a barcode image, enables complex background detection, decodes all supported barcode types, and writes the decoded data to a text file.
// Category-Description: This example demonstrates Aspose.BarCode's barcode recognition capabilities, focusing on the BarCodeReader class and its QualitySettings for handling complex backgrounds. Developers often need to read barcodes from images with noisy or patterned backgrounds; enabling ComplexBackgroundMode improves detection accuracy across various symbologies. The snippet shows typical steps: loading an image, configuring reader settings, decoding, and persisting results—common tasks in inventory, logistics, and document processing solutions.
// Prompt: Load a barcode image, set ComplexBackground to ComplexBackgroundMode.Enabled mode, decode, and save results to a text file.
// Tags: barcode, decoding, complexbackground, textoutput, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates loading a barcode image, enabling complex background detection,
/// decoding all supported barcode types, and writing the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode decoding and result persistence.
    /// </summary>
    static void Main()
    {
        // Define input image path and output text file path.
        string imagePath = "barcode.png";
        string outputPath = "decoded.txt";

        // Verify that the barcode image exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize the barcode reader for the image, supporting all barcode types.
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Enable complex background detection to improve recognition on noisy images.
            reader.QualitySettings.ComplexBackground = ComplexBackgroundMode.Enabled;

            // Perform the barcode reading operation.
            var results = reader.ReadBarCodes();

            // Write each decoded barcode's type and text to the output file.
            using (var writer = new StreamWriter(outputPath, false))
            {
                foreach (var result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }

            // Inform the user about the number of decoded barcodes and the output location.
            Console.WriteLine($"Decoded {results.Length} barcode(s). Results saved to {outputPath}");
        }
    }
}