// Title: Load GIF and decode all supported barcode types, save results to text file
// Description: Demonstrates loading a GIF image, using Aspose.BarCode to detect any barcode types present, and writing the decoded values to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader with DecodeType.AllSupportedTypes to scan images of various formats. It shows typical usage of BarCodeReader, BarCodeResult, and file I/O for exporting scan results, a common task for developers integrating barcode scanning into document processing or automation workflows.
// Prompt: Load a GIF file, set decode set to DecodeType.AllSupportedTypes, read any barcode types present, and save all results to none_scan.txt.
// Tags: barcode, gif, decodeallsupportedtypes, barcodereader, barcoderesult, fileoutput, aspnet, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads all supported barcode types from a GIF image
/// and writes the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Loads the image, performs barcode recognition, and saves the output.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Path to the input GIF image.
        string imagePath = "sample.gif";

        // Verify that the image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Path for the output text file that will contain scan results.
        string outputPath = "none_scan.txt";

        // Initialize the barcode reader to decode all supported barcode types.
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Perform the scan and retrieve all detected barcode results.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each result to the output file in "Type:Text" format.
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }
        }

        // Inform the user that scanning has completed successfully.
        Console.WriteLine($"Scanning completed. Results saved to {outputPath}");
    }
}