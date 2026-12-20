// Title: Read PNG barcode with BarCodeReader and save results to a text file
// Description: Demonstrates reading a PNG image containing a barcode using Aspose.BarCode, configuring deconvolution quality, and writing decoded results to an output text file.
// Category-Description: This example belongs to the Aspose.BarCode image recognition category, showcasing how to use BarCodeReader, QualitySettings, and BarCodeResult to extract barcode data from image files. Typical scenarios include batch processing of scanned documents, inventory automation, and mobile capture validation where developers need to decode various symbologies from raster images.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.Deconvolution = DeconvolutionMode.Normal, call ReadBarCodes(), save results to output.txt.
// Tags: barcode, png, read, deconvolution, output, textfile, aspose.barcode, barcodereader, barcoderesult

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a barcode from a PNG file using Aspose.BarCode,
/// applies normal deconvolution, and writes the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode recognition and persists results.
    /// </summary>
    static void Main()
    {
        // Define input PNG file containing the barcode and output text file for results
        string inputPath = "barcode.png";
        string outputPath = "output.txt";

        // Verify that the input file exists before attempting to read
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize BarCodeReader to detect all supported barcode types in the image
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
        {
            // Configure quality settings: use normal deconvolution to improve recognition
            reader.QualitySettings.Deconvolution = DeconvolutionMode.Normal;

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

        // Notify the user that the results have been saved
        Console.WriteLine($"Recognition results written to {outputPath}");
    }
}