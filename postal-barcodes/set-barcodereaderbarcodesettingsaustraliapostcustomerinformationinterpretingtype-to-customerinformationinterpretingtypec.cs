// Title: Decode Australia Post barcode from PNG and save extracted text
// Description: Demonstrates how to configure Australia Post barcode settings, read a PNG image, and write the decoded code text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on decoding specific symbologies such as Australia Post. It showcases the use of BarCodeReader, DecodeType, and BarcodeSettings to customize interpretation options, a common requirement for developers extracting postal information from scanned images. Suitable for search queries about reading Australia Post barcodes with Aspose.BarCode.
// Prompt: Set BarCodeReader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType to CustomerInformationInterpretingType.CTable before decoding PNG and extracting text. Read a supplied Australia Post PNG and save CodeText to a local text file.
// Tags: australia post, barcode decoding, png, text output, aspose.barcode, barcodereader, customerinformationinterpretingtype

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading an Australia Post barcode from a PNG file,
/// configuring the customer information interpreting type, and saving the decoded text.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Validates input file, decodes barcodes, and writes results to a text file.
    /// </summary>
    static void Main()
    {
        // Define input PNG file and output text file paths
        string inputPath = "AustraliaPost.png";
        string outputPath = "AustraliaPostCodeText.txt";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize the barcode reader for Australia Post symbology
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AustraliaPost))
        {
            // Set the interpreting type to CTable as required by the example
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.CTable;

            // Collect decoded code texts
            var codeTexts = new System.Collections.Generic.List<string>();

            // Iterate through all detected barcodes in the image
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
                codeTexts.Add(result.CodeText);
            }

            // Write the collected code texts to the output file if any were found
            if (codeTexts.Count > 0)
            {
                File.WriteAllLines(outputPath, codeTexts);
                Console.WriteLine($"Code texts saved to {outputPath}");
            }
            else
            {
                Console.WriteLine("No barcodes detected.");
            }
        }
    }
}