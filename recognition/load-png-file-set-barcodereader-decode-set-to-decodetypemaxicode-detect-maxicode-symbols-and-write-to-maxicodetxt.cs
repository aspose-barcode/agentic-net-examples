// Title: Detect MaxiCode from PNG and save to text file
// Description: This example loads a PNG image, uses Aspose.BarCode's BarCodeReader to decode MaxiCode symbols, and writes the decoded text to a .txt file.
// Category-Description: Demonstrates barcode recognition using Aspose.BarCode, focusing on the BarCodeReader class with DecodeType.MaxiCode. Typical use cases include scanning shipping labels or inventory tags that use MaxiCode, where developers need to extract encoded data from image files and persist results. This example belongs to the barcode reading category, showing how to configure decoding types, process results, and output them.
// Prompt: Load a PNG file, set BarCodeReader decode set to DecodeType.MaxiCode, detect MaxiCode symbols, and write to maxicode.txt.
// Tags: maxicode, barcode, decoding, reading, aspose.barcode, png, text output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates loading a PNG image, decoding MaxiCode barcodes, and writing the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Reads a PNG file, extracts MaxiCode data, and saves it to a .txt file.
    /// </summary>
    static void Main()
    {
        // Define input PNG file and output text file paths
        string inputPath = "input.png";
        string outputPath = "maxicode.txt";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Set the decode type to MaxiCode for the BarCodeReader
        BaseDecodeType decodeType = DecodeType.MaxiCode;

        // Initialize the reader with the image file and specified decode type
        using (var reader = new BarCodeReader(inputPath, decodeType))
        {
            // Read all detected barcodes from the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // Open a StreamWriter to create/overwrite the output text file
            using (var writer = new StreamWriter(outputPath, false))
            {
                // Write each decoded barcode's text to the file
                foreach (var result in results)
                {
                    writer.WriteLine(result.CodeText);
                }
            }
        }

        // Inform the user that the operation completed successfully
        Console.WriteLine($"Detection results written to {outputPath}");
    }
}