// Title: Batch generation of Postnet barcodes and saving as PNG files
// Description: Demonstrates how to generate multiple Postnet barcodes from a list (simulating a database column) and save each barcode image to a temporary folder.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.Postnet. It shows typical batch processing steps: configuring barcode parameters, iterating over data rows, and exporting images in PNG format. Developers working with postal barcodes often need to automate creation of large numbers of barcodes from database sources for shipping labels or tracking.
// Prompt: Generate a batch of Postnet barcodes from a database table column and save images to a specified folder.
// Tags: postnet, barcode, batch generation, image output, aspose.barcode, png

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a batch of Postnet barcode images and saves them to a folder.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates Postnet barcodes from simulated database values.
    /// </summary>
    static void Main()
    {
        // Simulated database values for Postnet barcodes (numeric strings)
        List<string> postnetCodes = new List<string>
        {
            "1159628792",
            "1234567890",
            "9876543210",
            "0012345678",
            "5555555555"
        };

        // Create a dedicated output folder in the system temporary directory
        string outputFolder = Path.Combine(Path.GetTempPath(), "PostnetBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);
        Console.WriteLine($"Saving barcodes to: {outputFolder}");

        int index = 1;
        // Iterate over each code and generate a corresponding barcode image
        foreach (string codeText in postnetCodes)
        {
            // Generate Postnet barcode using Aspose.BarCode
            using (var generator = new BarcodeGenerator(EncodeTypes.Postnet, codeText))
            {
                // Set common visual parameters for the barcode
                generator.Parameters.Barcode.XDimension.Pixels = 3f;          // Width of the smallest bar
                generator.Parameters.Barcode.BarHeight.Pixels = 50f;        // Overall height of the barcode
                generator.Parameters.Barcode.Postal.ShortBarHeight.Pixels = 20f; // Height of short bars specific to postal symbologies

                // Build a sequential file name for the output image
                string fileName = $"Postnet_{index:D3}.png";
                string filePath = Path.Combine(outputFolder, fileName);

                // Save the generated barcode as a PNG image
                generator.Save(filePath, BarCodeImageFormat.Png);
                Console.WriteLine($"Generated: {filePath}");
            }
            index++;
        }

        // Note: In a real implementation, the 'postnetCodes' list would be populated
        // by reading a database table column using ADO.NET (e.g., SqlConnection, SqlCommand).
        // The database access code is omitted here because the required packages are not
        // available in the snippet runner environment.
    }
}