// Title: Batch read Australia Post barcodes with CTable interpretation
// Description: Demonstrates generating a set of Australia Post barcodes, saving them as PNG files, and reading them back using the CTable customer information interpreting type.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator, BarCodeReader, and AustraliaPostSettings to encode and decode Australia Post barcodes, a common requirement for postal automation, logistics, and mailing applications. Developers often need to batch‑process images, configure encoding tables, and extract customer data from barcodes.
// Prompt: Create a sample that reads a batch of PNG files applying AustraliaPostSettings.CustomerInformationInterpretingType.CTable.
// Tags: barcode, australia post, ctable, batch processing, png, generation, recognition, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates batch generation and reading of Australia Post barcodes using the CTable interpreting type.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the sample. Generates PNG barcode images, reads them with CTable interpretation, and outputs results.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample batch
        string batchFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(batchFolder);

        // Sample Australia Post code texts (FCC + DPID + customer info) valid for CTable
        var codeTexts = new List<string>
        {
            "6201234567ASPOSE",   // FCC 62 + customer info "ASPOSE"
            "6201234567HELLO",    // another example
            "6201234567WORLD"     // another example
        };

        var generatedFiles = new List<string>();

        // Generate barcode images and store their file paths
        foreach (var text in codeTexts)
        {
            string filePath = Path.Combine(batchFolder, $"{text}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, text))
            {
                // Configure visual appearance
                generator.Parameters.Barcode.XDimension.Pixels = 4f;
                generator.Parameters.Barcode.BarHeight.Pixels = 50f;

                // Set the encoding table to CTable for customer information interpretation
                generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.CTable;

                // Save the barcode as a PNG image
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            generatedFiles.Add(filePath);
        }

        Console.WriteLine("Batch reading of Australia Post barcodes with CTable interpretation:");

        // Read each generated barcode applying CTable interpreting type
        foreach (var file in generatedFiles)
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
                    // Apply CTable interpretation for customer information
                    reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.CTable;

                    // Iterate through all detected barcodes in the image
                    foreach (var result in reader.ReadBarCodes())
                    {
                        Console.WriteLine($"File: {Path.GetFileName(file)}");
                        Console.WriteLine($"  CodeType: {result.CodeTypeName}");
                        Console.WriteLine($"  CodeText: {result.CodeText}");
                    }
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Skipping file due to load error: {Path.GetFileName(file)} - {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing file {Path.GetFileName(file)}: {ex.Message}");
            }
        }

        // Cleanup: optionally delete the temporary folder and its contents
        try
        {
            Directory.Delete(batchFolder, true);
        }
        catch
        {
            // Ignore any cleanup errors
        }
    }
}