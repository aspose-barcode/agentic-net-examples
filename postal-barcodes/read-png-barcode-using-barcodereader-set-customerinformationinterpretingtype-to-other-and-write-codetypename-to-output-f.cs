// Title: Read PNG barcode and output its symbology name
// Description: Demonstrates how to read a PNG image containing an Australia Post barcode, configure the customer information interpreting type, and write the detected barcode symbology names to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading category, illustrating the use of BarCodeReader with specific DecodeType settings and BarcodeSettings adjustments. It shows how to configure CustomerInformationInterpretingType, read barcodes from an image, and retrieve the CodeTypeName property. Developers working with barcode recognition, especially for Australia Post symbology, can use this pattern to extract barcode metadata and store results.
// Prompt: Read PNG barcode using BarCodeReader, set CustomerInformationInterpretingType to Other, and write CodeTypeName to output file.
// Tags: barcode, png, read, australiapost, customerinformationinterpretingtype, codetypename, output, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a PNG image containing an Australia Post barcode,
/// setting the CustomerInformationInterpretingType to Other, and writing
/// the detected barcode type names to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional input and output file paths,
    /// reads barcodes, and writes their CodeTypeName values.
    /// </summary>
    /// <param name="args">Command‑line arguments: [0] input PNG path, [1] output text path.</param>
    static void Main(string[] args)
    {
        // Determine input and output file paths, using defaults if not provided.
        string inputPath = args.Length > 0 ? args[0] : "barcode.png";
        string outputPath = args.Length > 1 ? args[1] : "CodeTypeName.txt";

        // Verify that the input file exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Initialize the barcode reader for Australia Post symbology.
            using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AustraliaPost))
            {
                // Set the customer information interpreting type to 'Other'.
                reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.Other;

                // Read all barcodes present in the image.
                BarCodeResult[] results = reader.ReadBarCodes();

                // If no barcodes were detected, inform the user and exit.
                if (results.Length == 0)
                {
                    Console.WriteLine("No barcode detected.");
                    return;
                }

                // Write each detected barcode's CodeTypeName to the output file.
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    foreach (BarCodeResult result in results)
                    {
                        writer.WriteLine(result.CodeTypeName);
                    }
                }

                Console.WriteLine($"CodeTypeName(s) written to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing.
            Console.WriteLine($"Error processing barcode: {ex.Message}");
        }
    }
}