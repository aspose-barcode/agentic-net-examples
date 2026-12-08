// Title: Batch generation of DataMatrix barcodes from a JSON array
// Description: Demonstrates reading a JSON array of strings and creating a DataMatrix barcode for each entry, saving the images to a temporary folder.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use BarcodeGenerator with EncodeTypes.DataMatrix, configure parameters, and export PNG images. Typical use cases include bulk barcode creation for inventory, labeling, or data encoding tasks where input data is supplied in JSON format. Developers often need to parse input, iterate over items, and save barcodes programmatically.
/// Prompt: Create a batch routine that reads a JSON array and produces DataMatrix barcodes saved to a specified folder.
/// Tags: datamatrix, barcode, generation, json, batch, aspose.barcode, png

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Program that reads a JSON array of strings and generates DataMatrix barcodes for each entry,
/// saving the resulting PNG files to a temporary output folder.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses JSON, creates output directory, generates barcodes, and logs progress.
    /// </summary>
    static void Main()
    {
        // Sample JSON array of code texts
        string json = "[\"Hello\",\"World\",\"12345\",\"DataMatrix\",\"Aspose\"]";

        // Deserialize JSON into a list of strings
        List<string> codeTexts;
        try
        {
            codeTexts = JsonSerializer.Deserialize<List<string>>(json);
            if (codeTexts == null)
                throw new ArgumentException("JSON deserialization returned null.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to parse JSON: {ex.Message}");
            return;
        }

        // Create a dedicated output folder in the system temporary directory
        string outputFolder = Path.Combine(Path.GetTempPath(), "DataMatrixBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);
        Console.WriteLine($"Barcodes will be saved to: {outputFolder}");

        // Iterate over each text value and generate a corresponding DataMatrix barcode
        for (int i = 0; i < codeTexts.Count; i++)
        {
            string text = codeTexts[i];
            string fileName = $"DataMatrix_{i + 1}.png";
            string filePath = Path.Combine(outputFolder, fileName);

            // Initialize the barcode generator with DataMatrix symbology and the current text
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, text))
            {
                // Set the module (pixel) size for the barcode
                generator.Parameters.Barcode.XDimension.Pixels = 4f;

                // Optional: choose a specific DataMatrix version (auto selection is default)
                // generator.Parameters.Barcode.DataMatrix.Version = DataMatrixVersion.ECC200_32x32;

                // Save the generated barcode as a PNG image
                generator.Save(filePath, BarCodeImageFormat.Png);
            }

            Console.WriteLine($"Generated barcode for \"{text}\" -> {filePath}");
        }

        Console.WriteLine("Batch barcode generation completed.");
    }
}