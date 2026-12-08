// Title: Read linked PDF417 barcode and output IsLinked flag
// Description: The example loads a PNG image containing a linked PDF417 barcode, reads the barcode, extracts the IsLinked property, and writes the result to a text file.
// Category-Description: This sample demonstrates Aspose.BarCode barcode recognition for PDF417 symbology. It uses BarCodeReader with DecodeType.Pdf417 and accesses the Extended.Pdf417.IsLinked property. Typical scenarios include validating linked PDF417 barcodes in documents or images and exporting the linkage status for downstream processing. Developers working with barcode scanning, data extraction, or document automation often need to read such metadata using Aspose.BarCode APIs.
/// Prompt: Read a supplied linked PDF417 PNG and save result.Extended.Pdf417.IsLinked to a text file.
/// Tags: pdf417, barcode, recognition, islinked, textfile, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates how to read a linked PDF417 barcode from an image and write the IsLinked flag to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Accepts optional command‑line arguments for input image path and output text file path.
    /// </summary>
    /// <param name="args">[0] – input PNG file (default: "linked.png"); [1] – output text file (default: "IsLinked.txt").</param>
    static void Main(string[] args)
    {
        // Resolve input and output paths, falling back to defaults when arguments are missing.
        string inputPath = args.Length > 0 ? args[0] : "linked.png";
        string outputPath = args.Length > 1 ? args[1] : "IsLinked.txt";

        // Verify that the input file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        bool found = false;

        // Initialize the barcode reader for PDF417 symbology.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.Pdf417))
        {
            // Iterate through detected barcodes (expecting only one relevant barcode).
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Extract the IsLinked flag from the extended PDF417 information.
                bool isLinked = result.Extended.Pdf417.IsLinked;

                // Write the flag value to the output text file.
                File.WriteAllText(outputPath, isLinked.ToString());

                // Inform the user via console.
                Console.WriteLine($"IsLinked: {isLinked}");

                found = true;
                break; // Only need the first barcode.
            }
        }

        // If no barcode was detected, write "False" to the output file.
        if (!found)
        {
            File.WriteAllText(outputPath, "False");
            Console.WriteLine("No barcode detected. Written False to output.");
        }
    }
}