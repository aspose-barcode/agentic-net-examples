// Title: Decode Australia Post barcode from PNG and write code text to file
// Description: Demonstrates how to configure Aspose.BarCode BarCodeReader for Australia Post symbology, interpret customer information as 'Other', read a PNG image, and save the extracted CodeText values to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with specific DecodeType settings. It showcases key API classes such as BarCodeReader, BarCodeResult, and BarcodeSettings for configuring symbology options. Typical use cases include processing shipping labels, postal barcodes, and extracting encoded data for downstream processing.
// Prompt: Configure BarCodeReader to use DecodeType.AustraliaPost, set CustomerInformationInterpretingType to Other, and decode PNG image. Read a supplied Australia Post PNG and save CodeText to a local text file.
// Tags: barcode, australia post, decode, png, text file, aspose.barcode, barcodereader, barcoderecognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program demonstrating decoding of Australia Post barcodes from a PNG image and saving the extracted code text.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads image path and output path from arguments, decodes barcodes, and writes code texts to a file.
    /// </summary>
    /// <param name="args">Command‑line arguments: [0] – image file path (optional), [1] – output text file path (optional).</param>
    static void Main(string[] args)
    {
        // Determine input image path and output text file path, using defaults if not supplied.
        string imagePath = args.Length > 0 ? args[0] : "AustraliaPostOther.png";
        string outputPath = args.Length > 1 ? args[1] : "AustraliaPostCodeText.txt";

        // Verify that the specified image file exists before proceeding.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize BarCodeReader for Australia Post symbology.
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AustraliaPost))
        {
            // Set the customer information interpreting type to 'Other'.
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.Other;

            // Collect all non‑empty CodeText values from detected barcodes.
            var codeTexts = new System.Collections.Generic.List<string>();

            // Iterate through each detected barcode result.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
                if (!string.IsNullOrEmpty(result.CodeText))
                {
                    codeTexts.Add(result.CodeText);
                }
            }

            // Write the collected code texts to the output file if any were found.
            if (codeTexts.Count > 0)
            {
                File.WriteAllLines(outputPath, codeTexts);
                Console.WriteLine($"CodeText saved to: {outputPath}");
            }
            else
            {
                Console.WriteLine("No barcode detected.");
            }
        }
    }
}