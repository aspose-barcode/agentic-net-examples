// Title: Read and filter barcodes from PNG, then save filtered texts
// Description: Generates a sample Code128 barcode image, reads all barcodes from the PNG, filters those containing '2023', and writes the matching code texts to a text file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It demonstrates how to use BarcodeGenerator to create a barcode image, BarCodeReader to decode barcodes from an image, and common .NET I/O classes to process and persist results. Developers working with barcode scanning, data extraction, or batch processing often need to generate test images, read multiple symbologies, filter decoded data, and store outcomes for downstream workflows.
// Prompt: Read barcodes from a PNG, filter results where CodeText contains '2023', and save the filtered texts to a file.
// Tags: barcode, code128, read, filter, png, txt, aspose.barcode, generation, recognition

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a barcode, reading it, filtering by code text, and saving results.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a temporary barcode image, reads barcodes, filters by "2023", and writes matches to a file.
    /// </summary>
    static void Main()
    {
        // Prepare temporary barcode image path
        string tempImagePath = Path.Combine(Path.GetTempPath(), "sample_barcode.png");

        // Generate a Code128 barcode containing "ABC2023XYZ" and save as PNG
        try
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ABC2023XYZ"))
            {
                generator.Save(tempImagePath, BarCodeImageFormat.Png);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to generate barcode image: {ex.Message}");
            return;
        }

        // Verify that the image file was created
        if (!File.Exists(tempImagePath))
        {
            Console.WriteLine("Barcode image file was not created.");
            return;
        }

        // Define output file path for filtered code texts
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "filtered_codes.txt");
        var filteredTexts = new List<string>();

        // Read all supported barcodes from the image and filter those containing "2023"
        using (var reader = new BarCodeReader(tempImagePath, DecodeType.AllSupportedTypes))
        {
            BarCodeResult[] results = reader.ReadBarCodes();
            foreach (BarCodeResult result in results)
            {
                if (!string.IsNullOrEmpty(result.CodeText) && result.CodeText.Contains("2023"))
                {
                    filteredTexts.Add(result.CodeText);
                }
            }
        }

        // Write the filtered code texts to the output file
        try
        {
            File.WriteAllLines(outputPath, filteredTexts);
            Console.WriteLine($"Filtered code texts saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }

        // Clean up the temporary barcode image file
        try
        {
            File.Delete(tempImagePath);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }
}