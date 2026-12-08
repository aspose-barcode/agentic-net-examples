// Title: Read Australia Post barcodes with IgnoreEndingFillingPatternsForCTable
// Description: Demonstrates generating Australia Post barcodes, saving them as PNG files, and reading them while ignoring ending filling patterns for CTable decoding.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and specific Australia Post settings such as CustomerInformationInterpretingType and IgnoreEndingFillingPatternsForCTable. Developers working with postal symbologies often need to generate test barcodes and reliably read them from image files, especially when handling CTable encoding.
// Prompt: Develop a service that reads Australia Post barcodes from a network share and applies IgnoreEndingFillingPatternsForCTable.
// Tags: australia post, barcode generation, barcode recognition, png, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates Australia Post barcodes, saves them as PNG images,
/// and reads them back with the IgnoreEndingFillingPatternsForCTable option enabled.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates temporary barcodes, reads them, and cleans up.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Create a unique temporary folder for the sample barcodes
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // --------------------------------------------------------------------
        // Define sample Australia Post barcode texts
        // --------------------------------------------------------------------
        var barcodeTexts = new List<string>
        {
            "620123456701234", // example with customer info
            "6201234567END"    // example that may contain filling patterns
        };

        var barcodeFiles = new List<string>();

        // --------------------------------------------------------------------
        // Generate barcode images and store their file paths
        // --------------------------------------------------------------------
        foreach (string text in barcodeTexts)
        {
            string filePath = Path.Combine(tempFolder, $"AustraliaPost_{text}.png");
            try
            {
                using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, text))
                {
                    // Configure visual appearance
                    generator.Parameters.Barcode.XDimension.Pixels = 4f;
                    generator.Parameters.Barcode.BarHeight.Pixels = 50f;

                    // Use CTable encoding for customer information
                    generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.CTable;

                    // Save as PNG
                    generator.Save(filePath, BarCodeImageFormat.Png);
                }

                barcodeFiles.Add(filePath);
                Console.WriteLine($"Generated barcode: {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to generate barcode for text '{text}': {ex.Message}");
            }
        }

        // --------------------------------------------------------------------
        // Read the generated barcodes with IgnoreEndingFillingPatternsForCTable enabled
        // --------------------------------------------------------------------
        foreach (string file in barcodeFiles)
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
                    // Set decoding options for Australia Post
                    reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.CTable;
                    reader.BarcodeSettings.AustraliaPost.IgnoreEndingFillingPatternsForCTable = true;

                    // Iterate through all detected barcodes in the image
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        Console.WriteLine($"File: {Path.GetFileName(file)}");
                        Console.WriteLine($"  CodeType: {result.CodeTypeName}");
                        Console.WriteLine($"  CodeText: {result.CodeText}");
                    }
                }
            }
            catch (ArgumentException ae)
            {
                Console.WriteLine($"Image loading failed for file '{file}': {ae.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading barcode from file '{file}': {ex.Message}");
            }
        }

        // --------------------------------------------------------------------
        // Cleanup: delete temporary folder and its contents
        // --------------------------------------------------------------------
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