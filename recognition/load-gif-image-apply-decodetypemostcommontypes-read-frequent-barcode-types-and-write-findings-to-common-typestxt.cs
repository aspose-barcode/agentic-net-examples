// Title: Detect Most Common Barcode Types in a GIF Image
// Description: Loads a GIF image, scans it for the most common barcode symbologies, and writes the detected types to a text file.
// Category-Description: This example demonstrates barcode detection using Aspose.BarCode's recognition API. It utilizes BarCodeReader with DecodeType.MostCommonTypes to quickly identify frequent symbologies in an image. Developers often use these classes for batch processing, inventory checks, or validating barcode presence across various image formats.
// Prompt: Load a GIF image, apply DecodeType.MostCommonTypes, read frequent barcode types, and write findings to common_types.txt.
// Tags: barcode symbology, detection, gif, decode type, most common types, output file, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates how to read the most common barcode types from a GIF image using Aspose.BarCode and write the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional image path argument, scans the image for common barcodes, and outputs the detected types.
    /// </summary>
    /// <param name="args">Command‑line arguments; the first argument can specify the GIF file path.</param>
    static void Main(string[] args)
    {
        // Determine the image file to process; default to "sample.gif" if no argument is provided.
        string imagePath = args.Length > 0 ? args[0] : "sample.gif";

        // Verify that the specified file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Use a HashSet to collect unique barcode type names found in the image.
        var foundTypes = new HashSet<string>();

        // Initialize BarCodeReader with DecodeType.MostCommonTypes to focus on frequent symbologies.
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.MostCommonTypes))
        {
            // Iterate through all detected barcodes.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Add non‑empty type names to the set.
                if (!string.IsNullOrEmpty(result.CodeTypeName))
                {
                    foundTypes.Add(result.CodeTypeName);
                }
            }
        }

        // Define the output text file path.
        string outputPath = "common_types.txt";

        // Write the collected barcode type names to the file, handling any I/O errors.
        try
        {
            File.WriteAllLines(outputPath, foundTypes);
            Console.WriteLine($"Detected barcode types written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}