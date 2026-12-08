// Title: Batch generate Code 16K barcodes and save as BMP files
// Description: Demonstrates how to generate multiple Code 16K barcodes from a list of product IDs and store each barcode as a BMP image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating batch creation of Code 16K symbology using the BarcodeGenerator class. It shows typical usage of EncodeTypes, barcode parameters, and BarCodeImageFormat for saving images, a common requirement for inventory and product labeling systems. Developers often need to automate barcode creation for large datasets, customize dimensions, and output to various image formats.
// Prompt: Batch generate Code 16K barcodes for product ID list, storing each as BMP file.
// Tags: code16k, barcode, generation, bmp, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Program that batch generates Code 16K barcodes for a set of product IDs and saves them as BMP files.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates an output folder, iterates over product IDs, generates barcodes, and writes BMP files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary output folder for the generated images
        string outputFolder = Path.Combine(Path.GetTempPath(), "Code16KBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Sample list of product IDs to be encoded as barcodes
        List<string> productIds = new List<string>
        {
            "1234567890123",
            "9876543210987",
            "A1B2C3D4E5F6G7H8I9J0",
            "CODE16KTEST001",
            "PRODUCT-XYZ-2023"
        };

        // Iterate through each product ID and generate a corresponding Code 16K barcode
        foreach (string id in productIds)
        {
            // Initialize the barcode generator with Code 16K symbology and the current product ID
            using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, id))
            {
                // Set the module (X) dimension to 2 pixels for better readability
                generator.Parameters.Barcode.XDimension.Pixels = 2f;

                // Adjust the aspect ratio; values greater than 8 are recommended for Code 16K
                generator.Parameters.Barcode.Code16K.AspectRatio = 10;

                // Build a safe file name and save the barcode as a BMP image
                string filePath = Path.Combine(outputFolder, $"{SanitizeFileName(id)}.bmp");
                generator.Save(filePath, BarCodeImageFormat.Bmp);

                // Inform the user about the generated file location
                Console.WriteLine($"Generated barcode for '{id}' at: {filePath}");
            }
        }

        Console.WriteLine("Batch generation completed.");
    }

    // Helper method to replace invalid filename characters with an underscore
    private static string SanitizeFileName(string name)
    {
        foreach (char c in Path.GetInvalidFileNameChars())
        {
            name = name.Replace(c, '_');
        }
        return name;
    }
}