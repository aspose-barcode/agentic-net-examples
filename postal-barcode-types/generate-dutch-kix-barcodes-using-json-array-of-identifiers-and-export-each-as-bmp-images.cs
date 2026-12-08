// Title: Generate Dutch KIX barcodes from JSON identifiers and save as BMP files
// Description: The example reads a JSON array of identifier strings, creates a Dutch KIX barcode for each, and writes the images as BMP files to a temporary folder.
// Category-Description: This sample belongs to the batch barcode generation category of Aspose.BarCode. It demonstrates how to use the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to convert a collection of data values into barcode images. Typical scenarios include bulk creation of barcodes for inventory, shipping labels, or product tracking, where developers need to parse input data (e.g., JSON) and export each barcode in a specific image format.
// Prompt: Generate Dutch KIX barcodes using a JSON array of identifiers and export each as BMP images.
// Tags: dutchkix, barcode, generation, json, bmp, aspose.barcode, batch, image-export

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate Dutch KIX barcodes from a JSON array of identifiers
/// and save each barcode as a BMP image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Parses JSON, generates barcodes, and writes BMP files.
    /// </summary>
    static void Main()
    {
        // Sample JSON array of identifiers
        string json = "[\"123456ASPOSE\",\"9876543210\",\"AB12CD34\"]";

        // Deserialize JSON into a list of strings
        List<string> identifiers;
        try
        {
            identifiers = JsonSerializer.Deserialize<List<string>>(json);
            if (identifiers == null)
            {
                Console.WriteLine("No identifiers found in JSON.");
                return;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to parse JSON: {ex.Message}");
            return;
        }

        // Create a unique temporary output directory
        string outputDir = Path.Combine(Path.GetTempPath(), "DutchKIX_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Iterate over each identifier and generate a barcode
        for (int i = 0; i < identifiers.Count; i++)
        {
            string codeText = identifiers[i];

            // Ensure the filename is safe for the file system
            string safeFileName = string.Join("_", codeText.Split(Path.GetInvalidFileNameChars()));
            string filePath = Path.Combine(outputDir, safeFileName + ".bmp");

            try
            {
                // Initialize the barcode generator for Dutch KIX symbology
                using (var generator = new BarcodeGenerator(EncodeTypes.DutchKIX, codeText))
                {
                    // Optional: adjust barcode dimensions
                    generator.Parameters.Barcode.XDimension.Pixels = 4;
                    generator.Parameters.Barcode.BarHeight.Pixels = 50;

                    // Save the generated barcode as a BMP image
                    generator.Save(filePath, BarCodeImageFormat.Bmp);
                }

                Console.WriteLine($"Generated barcode for '{codeText}' at: {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generating barcode for '{codeText}': {ex.Message}");
            }
        }

        Console.WriteLine($"All barcodes saved to: {outputDir}");
    }
}