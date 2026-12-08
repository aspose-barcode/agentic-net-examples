// Title: Read barcodes from PNG, convert to uppercase, and save to file
// Description: Demonstrates how to read barcodes from a PNG image using Aspose.BarCode, transform the decoded text to uppercase, and write the results to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition and generation category. It showcases the BarCodeReader for detecting any supported symbology, the BarcodeGenerator for creating sample images, and common file I/O operations. Developers often need to batch‑process scanned barcodes, normalize the data, and persist it for downstream systems.
// Prompt: Read barcodes from a PNG, retrieve CodeText, convert each to uppercase, and save the uppercase strings to a file.
// Tags: barcode reading, code text, uppercase, file output, aspose.barcode, barcodegenerator, barcodereader

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads barcodes from a PNG image, converts each decoded text to uppercase,
/// and saves the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define temporary file paths for the sample image and the output text file.
        string imagePath = Path.Combine(Path.GetTempPath(), "sample.png");
        string outputPath = Path.Combine(Path.GetTempPath(), "uppercase_codes.txt");

        // Generate a sample barcode image if it does not already exist.
        if (!File.Exists(imagePath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "HelloWorld"))
            {
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // Verify that the image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // List to collect the uppercase code texts extracted from the image.
        List<string> uppercaseTexts = new List<string>();

        // Use AllSupportedTypes to allow detection of any barcode symbology present.
        BaseDecodeType decodeType = DecodeType.AllSupportedTypes;

        // Read barcodes from the image using BarCodeReader.
        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Ensure the decoded text is not null or empty before processing.
                if (!string.IsNullOrEmpty(result.CodeText))
                {
                    // Convert the decoded text to uppercase using invariant culture.
                    uppercaseTexts.Add(result.CodeText.ToUpperInvariant());
                }
            }
        }

        // Attempt to write the uppercase strings to the output file.
        try
        {
            File.WriteAllLines(outputPath, uppercaseTexts);
            Console.WriteLine($"Uppercase code texts saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}