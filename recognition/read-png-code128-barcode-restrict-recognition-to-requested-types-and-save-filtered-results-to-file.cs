// Title: Read and filter Code128 barcode from PNG image
// Description: Demonstrates how to read a PNG image containing a Code128 barcode, restrict recognition to that symbology, and write the filtered results to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the BarCodeReader class with DecodeType filtering. Developers often need to process images containing multiple barcode types but only extract specific symbologies such as Code128. The snippet illustrates loading an image, applying a type filter, iterating results, and persisting them, which is a common task in inventory, shipping, and document automation solutions.
// Prompt: Read a PNG Code128 barcode, restrict recognition to requested types, and save filtered results to a file.
// Tags: code128, barcode, recognition, filter, png, txt, aspose.barcode, generation, reading

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a PNG image, extracts only Code128 barcodes,
/// and writes the filtered results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Paths for input image and output text file
        string inputPath = "code128.png";
        string outputPath = "filtered_results.txt";

        // If the input image does not exist, generate a sample Code128 barcode image
        if (!File.Exists(inputPath))
        {
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
            {
                generator.Save(inputPath, BarCodeImageFormat.Png);
            }
        }

        // Verify the input file exists before attempting to read it
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Create a BarCodeReader that is restricted to Code128 symbology
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.Code128))
        {
            // Read all barcodes that match the specified DecodeType
            BarCodeResult[] results = reader.ReadBarCodes();

            // Collect filtered barcode information for output
            var lines = new System.Collections.Generic.List<string>();
            foreach (BarCodeResult result in results)
            {
                // Additional safety check to ensure the result is Code128
                if (string.Equals(result.CodeTypeName, "Code128", StringComparison.OrdinalIgnoreCase))
                {
                    lines.Add($"{result.CodeTypeName}:{result.CodeText}");
                }
            }

            // Write the filtered results to the output file
            try
            {
                File.WriteAllLines(outputPath, lines);
                Console.WriteLine($"Filtered results written to {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write results: {ex.Message}");
            }
        }
    }
}