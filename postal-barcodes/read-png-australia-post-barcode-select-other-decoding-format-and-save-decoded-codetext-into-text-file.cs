// Title: Read Australia Post barcode with "Other" decoding format and save text
// Description: Demonstrates generating an Australia Post barcode using the "Other" customer information interpreting type, reading it back, and writing the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows how to use BarcodeGenerator to create an Australia Post barcode, configure the AustralianPost encoding table, and then use BarCodeReader with DecodeType.AustraliaPost and specific BarcodeSettings to decode the barcode. Developers working with postal symbologies often need to generate barcodes for testing and extract embedded data programmatically; this snippet illustrates the typical workflow using Aspose.BarCode classes such as BarcodeGenerator, BarCodeReader, and BarCodeResult.
// Prompt: Read a PNG Australia Post barcode, select Other decoding format, and save decoded CodeText into a text file.
// Tags: australia post, barcode, generation, recognition, decoding, other, png, txt, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating and reading an Australia Post barcode with the "Other" decoding format,
/// then saving the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it, and writes the decoded text.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Create a unique temporary folder for the demo files
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define paths for the generated barcode image and the output text file
        string barcodePath = Path.Combine(tempDir, "AustraliaPostOther.png");
        string outputPath = Path.Combine(tempDir, "DecodedText.txt");

        // Generate a sample Australia Post barcode using the "Other" encoding table
        using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, "6201234567321032103210"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.BarHeight.Pixels = 50;
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.Other;
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image not found.");
            return;
        }

        // Read the barcode image using the "Other" decoding format
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AustraliaPost))
        {
            // Configure the reader to interpret the customer information as "Other"
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.Other;
            BarCodeResult[] results = reader.ReadBarCodes();

            // If a barcode was detected, write its decoded text to the output file
            if (results.Length > 0)
            {
                string codeText = results[0].CodeText;
                File.WriteAllText(outputPath, codeText);
                Console.WriteLine($"Decoded text saved to: {outputPath}");
            }
            else
            {
                Console.WriteLine("No barcode detected.");
            }
        }
    }
}