// Title: Read batch of TIFF images with Australia Post NTable interpreting type
// Description: Demonstrates generating Australia Post barcodes, saving them as TIFF files, and reading them back using the NTable customer information interpreting type.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding them, and the AustraliaPostSettings.CustomerInformationInterpretingType enumeration to control how customer information is interpreted. Typical use cases include batch processing of postal barcodes in TIFF format, where developers need to apply specific encoding tables during both generation and reading phases.
// Prompt: Create a sample that reads a batch of TIFF images applying AustraliaPostSettings.CustomerInformationInterpretingType.NTable.
// Tags: australia post, barcode generation, barcode reading, tiff, ntable, customerinformationinterpretingtype

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates Australia Post barcodes, saves them as TIFF images,
/// and reads them back applying the NTable customer information interpreting type.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the sample. Executes barcode generation, saving, reading, and cleanup.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "AustraliaPostBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define sample Australia Post code texts (FCC + DPID + optional customer info)
        List<string> codeTexts = new List<string>
        {
            "6201234567",          // FCC=62, no customer info
            "6201234567012",       // FCC=62, 2 NTable digits
            "62012345670123",      // FCC=62, 3 NTable digits
            "6201234567012345",    // FCC=62, 5 NTable digits (max for NTable)
            "62012345670123456"    // FCC=62, exceeds NTable limit (will be ignored on generation)
        };

        // Collection to hold generated image file paths
        List<string> imageFiles = new List<string>();

        // -----------------------------------------------------------------
        // Generate barcode images and save them as TIFF files
        // -----------------------------------------------------------------
        foreach (string text in codeTexts)
        {
            try
            {
                using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, text))
                {
                    // Apply NTable interpreting type for encoding
                    generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.NTable;

                    // Build file path and save the barcode as a TIFF image
                    string filePath = Path.Combine(tempFolder, $"AustraliaPost_{text}.tiff");
                    generator.Save(filePath, BarCodeImageFormat.Tiff);
                    imageFiles.Add(filePath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to generate barcode for '{text}': {ex.Message}");
            }
        }

        // -----------------------------------------------------------------
        // Read each TIFF image applying NTable settings for decoding
        // -----------------------------------------------------------------
        foreach (string file in imageFiles)
        {
            if (!File.Exists(file))
            {
                Console.WriteLine($"File not found: {file}");
                continue;
            }

            try
            {
                using (var reader = new BarCodeReader(file, DecodeType.AustraliaPost))
                {
                    // Set NTable interpreting type for reading
                    reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.NTable;

                    // Iterate through all detected barcodes in the image
                    foreach (var result in reader.ReadBarCodes())
                    {
                        Console.WriteLine($"File: {Path.GetFileName(file)}");
                        Console.WriteLine($"  CodeType: {result.CodeTypeName}");
                        Console.WriteLine($"  CodeText: {result.CodeText}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading file '{file}': {ex.Message}");
            }
        }

        // -----------------------------------------------------------------
        // Cleanup: delete temporary folder and its contents
        // -----------------------------------------------------------------
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }
}