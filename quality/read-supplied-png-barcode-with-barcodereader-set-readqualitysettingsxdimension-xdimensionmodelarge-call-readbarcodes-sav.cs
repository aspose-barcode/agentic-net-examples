// Title: Read PNG barcode and save results to text file using Aspose.BarCode
// Description: Demonstrates how to read a PNG image containing barcodes with BarCodeReader, configure X‑Dimension quality setting, and write decoded values to an output text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader and its QualitySettings to decode barcodes from image files. Developers often need to adjust recognition parameters such as XDimension for better accuracy, iterate over multiple decoded results, and export them to a file. The snippet shows typical usage of DecodeType, BarCodeResult, and StreamWriter for batch processing.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.XDimension = XDimensionMode.Large, call ReadBarCodes(), save results to output.txt.
// Tags: barcode,reading,recognition,png,txt,aspose.barcode,barcodereader,qualitysettings,xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading barcodes from a PNG image using Aspose.BarCode and saving the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Reads barcodes from "barcode.png", configures XDimension, and writes results to "output.txt".
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Path to the input PNG image containing barcodes.
        string imagePath = "barcode.png";

        // Verify that the image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Path to the output text file where decoded results will be saved.
        string outputPath = "output.txt";

        // Initialize BarCodeReader for all supported barcode types.
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Set the X‑Dimension quality setting to Large for improved recognition of certain symbologies.
            reader.QualitySettings.XDimension = XDimensionMode.Large;

            // Perform the barcode recognition and retrieve all results.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded barcode's type and text to the output file.
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }

            // Inform the user about the number of barcodes read and the location of the output file.
            Console.WriteLine($"Read {results.Length} barcode(s). Results saved to {outputPath}");
        }
    }
}