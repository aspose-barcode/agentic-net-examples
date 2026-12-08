// Title: Retrieve IsLinked Flag from MacroPdf417 Barcode and Save to Text File
// Description: Loads a MacroPdf417 barcode image, extracts the IsLinked property, and writes the boolean value to a text file.
// Category-Description: This example demonstrates how to use Aspose.BarCode's barcode recognition API to read extended PDF417 properties. It focuses on the BarCodeReader class with DecodeType.MacroPdf417, accessing the Extended.Pdf417.IsLinked flag. Developers working with PDF417 or MacroPDF417 symbologies often need to inspect linkage information for multi-part barcodes, making this pattern useful for validation, data extraction, and workflow automation.
// Prompt: Load the MacroPdf417 PNG, retrieve the IsLinked flag and write the flag to a text file.
// Tags: barcode, pdf417, macropdf417, islinked, read, write, text file, aspose.barcode, barcoderecognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a MacroPdf417 barcode, retrieving its IsLinked flag, and saving the result to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Accepts optional input and output file paths, reads the barcode, and writes the IsLinked flag.
    /// </summary>
    /// <param name="args">Command‑line arguments: [0] = input image path, [1] = output text file path.</param>
    static void Main(string[] args)
    {
        // Determine input and output file paths, using defaults if not provided.
        string inputPath = args.Length > 0 ? args[0] : "MacroPdf417.png";
        string outputPath = args.Length > 1 ? args[1] : "IsLinked.txt";

        // Verify that the input image exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        bool flagFound = false;   // Indicates whether a barcode was detected.
        bool isLinked = false;    // Holds the retrieved IsLinked flag value.

        // Initialize the barcode reader for MacroPdf417 symbology.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.MacroPdf417))
        {
            // Iterate through detected barcodes (expecting at most one).
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Access the extended PDF417 information to get the IsLinked flag.
                isLinked = result.Extended.Pdf417.IsLinked;
                flagFound = true;
                break; // Exit after the first barcode is processed.
            }
        }

        // If no barcode was found, inform the user and exit.
        if (!flagFound)
        {
            Console.WriteLine("No barcode detected in the image.");
            return;
        }

        // Write the boolean flag to the specified text file.
        File.WriteAllText(outputPath, isLinked.ToString());
        Console.WriteLine($"IsLinked flag written to {outputPath}: {isLinked}");
    }
}