// Title: Read GS1 Code128 barcode with default checksum validation and write decoded text to a file
// Description: Demonstrates reading a GS1 Code128 barcode image, validating its checksum using the default mode, and saving the decoded text to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category. It shows how to use BarCodeReader, BarcodeSettings, and ChecksumValidation to decode GS1 Code128 symbols. Typical use cases include inventory management, product tracking, and data capture where checksum verification is required. Developers often need to generate sample barcodes, read them, and persist the extracted data.
// Prompt: Read a GS1 Code128 barcode image with checksum validation Default and write decoded text to a file.
// Tags: gs1,code128,barcode,read,checksum,validation,file,output,aspose.barcode,generation,recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates (if needed), reads, and saves the decoded text of a GS1 Code128 barcode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a sample barcode if missing, reads it with default checksum validation, and writes the result to a file.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths relative to the current directory.
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1code128.png");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "decoded.txt");

        // If the barcode image does not exist, generate a sample GS1 Code128 barcode.
        if (!File.Exists(inputPath))
        {
            // Create a barcode generator for Code128 with a GS1 data string.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "0101234567890128"))
            {
                // Set the X-dimension (module width) to 2 pixels for better readability.
                generator.Parameters.Barcode.XDimension.Pixels = 2f;
                // Save the generated barcode as a PNG image.
                generator.Save(inputPath, BarCodeImageFormat.Png);
            }
        }

        // Verify that the input file now exists; if not, report the error and exit.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        string decodedText = string.Empty;

        // Initialize a barcode reader for Code128 symbology.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.Code128))
        {
            // Apply default checksum validation (required for GS1 Code128).
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;

            // Read the first barcode found in the image.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                decodedText = result.CodeText;
                break; // Stop after the first successful read.
            }
        }

        // Attempt to write the decoded text to the output file.
        try
        {
            File.WriteAllText(outputPath, decodedText);
            Console.WriteLine($"Decoded text written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}