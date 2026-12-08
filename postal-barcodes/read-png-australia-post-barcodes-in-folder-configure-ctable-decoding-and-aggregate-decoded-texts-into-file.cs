// Title: Read and decode Australia Post barcodes with CTable, then aggregate results
// Description: Demonstrates generating Australia Post barcodes with CTable customer information, reading them back using CTable decoding, and writing all decoded texts to a single file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and the CustomerInformationInterpretingType.CTable setting to interpret Australia Post customer data. Developers working with postal services, batch processing, or bulk barcode handling can use these APIs to automate encoding, decoding, and result aggregation.
// Prompt: Read PNG Australia Post barcodes in a folder, configure CTable decoding, and aggregate decoded texts into a file.
// Tags: australia post, ctable, barcode generation, barcode recognition, png, aggregation, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating Australia Post barcodes with CTable encoding, reading them back, and aggregating decoded texts.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample barcodes, decodes them using CTable settings, and writes all decoded texts to a file.
    /// </summary>
    static void Main()
    {
        // -----------------------------------------------------------------
        // Create a unique temporary folder for the sample barcodes
        // -----------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // -----------------------------------------------------------------
        // Define sample Australia Post code texts (FCC 59 with CTable customer info, up to 5 chars)
        // -----------------------------------------------------------------
        var codeTexts = new List<string>
        {
            "5901234567AB",      // 2 CTable chars
            "5901234567XYZ",     // 3 CTable chars
            "590123456712345",   // 5 CTable chars (digits allowed)
            "5901234567A1B2C",   // 5 CTable chars mixed
            "5901234567HELLO"    // 5 CTable chars letters
        };

        // -----------------------------------------------------------------
        // Generate barcode images and keep their file paths
        // -----------------------------------------------------------------
        var barcodeFiles = new List<string>();
        int index = 1;
        foreach (var text in codeTexts)
        {
            string filePath = Path.Combine(tempFolder, $"AustraliaPost_{index}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, text))
            {
                // Set visual parameters
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Parameters.Barcode.BarHeight.Pixels = 50;

                // Enable CTable decoding for customer information
                generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.CTable;

                // Save as PNG
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            barcodeFiles.Add(filePath);
            index++;
        }

        // -----------------------------------------------------------------
        // Read barcodes with CTable decoding and collect decoded texts
        // -----------------------------------------------------------------
        var decodedTexts = new List<string>();
        foreach (var file in barcodeFiles)
        {
            if (!File.Exists(file))
            {
                Console.WriteLine($"Warning: File not found - {file}");
                continue;
            }

            try
            {
                using (var reader = new BarCodeReader(file, DecodeType.AustraliaPost))
                {
                    // Configure reader to interpret customer information using CTable
                    reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.CTable;

                    // Read all barcodes in the image
                    foreach (var result in reader.ReadBarCodes())
                    {
                        if (!string.IsNullOrEmpty(result.CodeText))
                        {
                            decodedTexts.Add(result.CodeText);
                        }
                    }
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error reading file {file}: {ex.Message}");
            }
        }

        // -----------------------------------------------------------------
        // Aggregate decoded texts into a single file
        // -----------------------------------------------------------------
        string outputFile = Path.Combine(tempFolder, "Aggregated.txt");
        File.WriteAllLines(outputFile, decodedTexts);
        Console.WriteLine($"Aggregated {decodedTexts.Count} decoded texts to: {outputFile}");
    }
}