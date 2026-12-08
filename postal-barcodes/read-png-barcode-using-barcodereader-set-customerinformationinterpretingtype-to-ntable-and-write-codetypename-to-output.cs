// Title: Read PNG barcode and output code type names using BarCodeReader
// Description: Demonstrates how to read a PNG image containing an Australia Post barcode, configure customer information interpretation, and write the detected barcode type names to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading category, showcasing the use of BarCodeReader and related settings classes to extract barcode information from image files. Typical use cases include scanning shipping labels, inventory tags, or any image‑based barcode source where developers need to interpret specific symbology details such as Australia Post customer data. The example highlights configuring BarcodeSettings for specialized decoding scenarios, a common requirement in automated data capture solutions.
// Prompt: Read PNG barcode using BarCodeReader, set CustomerInformationInterpretingType to NTable, and write CodeTypeName to output file.
// Tags: barcode, png, read, australiapost, customerinformation, ntable, codetypename, output, aspose.barcode, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a PNG image containing an Australia Post barcode,
/// sets the customer information interpreting type to NTable, and writes the
/// detected barcode type names to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Accepts optional command‑line arguments for input and output paths.
    /// </summary>
    /// <param name="args">Optional arguments: [0] = input PNG path, [1] = output text file path.</param>
    static void Main(string[] args)
    {
        // Default file paths
        string inputPath = "barcode.png";
        string outputPath = "output.txt";

        // Override defaults with command‑line arguments if provided
        if (args.Length >= 1)
            inputPath = args[0];
        if (args.Length >= 2)
            outputPath = args[1];

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Initialize the barcode reader for Australia Post symbology
            using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AustraliaPost))
            {
                // Configure the reader to interpret customer information using the N‑Table format
                reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.NTable;

                // Perform the barcode detection
                BarCodeResult[] results = reader.ReadBarCodes();

                // Write each detected barcode's type name to the output file
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    foreach (BarCodeResult result in results)
                    {
                        writer.WriteLine(result.CodeTypeName);
                    }
                }
            }

            Console.WriteLine($"Code type names written to {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}