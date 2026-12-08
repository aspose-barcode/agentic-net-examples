// Title: Batch generation of DotCode barcodes from a text file
// Description: This example reads each line from a text file and generates a DotCode barcode image, storing the results in a temporary folder.
// Category-Description: Demonstrates bulk barcode creation using Aspose.BarCode. It showcases the BarcodeGenerator class with EncodeTypes.DotCode, configuring parameters, and saving images in PNG format. Ideal for developers who need to automate barcode production for large data sets, such as inventory lists or QR‑like encoding tasks.
// Prompt: Create a batch script that reads lines from a text file and generates corresponding DotCode images.
// Tags: dotcode, barcode generation, batch processing, png, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Program that reads a text file and generates DotCode barcode images for each line.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Performs file preparation, reads input lines, and creates barcode images.
    /// </summary>
    static void Main()
    {
        // Define the input text file path (located in the current working directory)
        string inputFile = Path.Combine(Directory.GetCurrentDirectory(), "dotcode_input.txt");

        // If the input file does not exist, create a sample file with example data
        if (!File.Exists(inputFile))
        {
            var sampleLines = new List<string>
            {
                "HelloWorld",
                "Aspose.BarCode",
                "1234567890",
                "DotCodeSample",
                "🚀"
            };
            File.WriteAllLines(inputFile, sampleLines);
            Console.WriteLine($"Sample input file created at: {inputFile}");
        }

        // Attempt to read all lines from the input file
        string[] lines;
        try
        {
            lines = File.ReadAllLines(inputFile);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to read input file: {ex.Message}");
            return;
        }

        // Create a unique temporary folder to store the generated barcode images
        string outputFolder = Path.Combine(Path.GetTempPath(), "DotCodeBatch_" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(outputFolder);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to create output folder: {ex.Message}");
            return;
        }

        Console.WriteLine($"Generating DotCode images in: {outputFolder}");

        // Iterate over each line and generate a corresponding DotCode barcode image
        for (int i = 0; i < lines.Length; i++)
        {
            string codeText = lines[i];
            if (string.IsNullOrWhiteSpace(codeText))
            {
                continue; // Skip empty lines
            }

            // Build a safe file name for the output image
            string safeFileName = $"DotCode_{i + 1}.png";
            string outputPath = Path.Combine(outputFolder, safeFileName);

            try
            {
                // Initialize the barcode generator for DotCode symbology with the current line's text
                using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, codeText))
                {
                    // Optional: increase XDimension for better visual clarity
                    generator.Parameters.Barcode.XDimension.Pixels = 5f;

                    // Save the generated barcode as a PNG image
                    generator.Save(outputPath, BarCodeImageFormat.Png);
                }

                Console.WriteLine($"Generated: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generating barcode for line {i + 1}: {ex.Message}");
            }
        }

        Console.WriteLine("Batch generation completed.");
    }
}