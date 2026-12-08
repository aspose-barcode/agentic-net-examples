// Title: Batch generate Code128 barcodes from a JSON array and save as JPEG
// Description: Demonstrates deserializing a JSON array of strings, creating a Code128 barcode for each element, and writing the results as JPEG images.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating bulk barcode creation using the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical scenarios include preparing product labels, inventory tags, or any situation where many barcodes must be produced programmatically. Developers often need to loop through data sources, configure generator parameters, and export images in common formats such as JPEG or PNG.
// Prompt: Batch generate barcodes from a JSON array, using each element as CodeText and saving each as JPEG.
// Tags: code128, barcode generation, json, batch, jpeg, aspose.barcode, aspnet

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Provides an example that reads a JSON array of code texts, generates Code128 barcodes,
/// and writes each barcode image to a JPEG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that performs the batch barcode generation.
    /// </summary>
    static void Main()
    {
        // Define a sample JSON array containing the code texts for the barcodes.
        string json = "[\"123456\",\"ABCDEF\",\"9876543210\"]";

        // Deserialize the JSON into a list of strings.
        List<string> codeTexts = JsonSerializer.Deserialize<List<string>>(json);
        if (codeTexts == null || codeTexts.Count == 0)
        {
            Console.WriteLine("No code texts found in JSON.");
            return;
        }

        // Create a unique temporary directory to store the generated barcode images.
        string outputDir = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Iterate over each code text and generate a corresponding barcode image.
        for (int i = 0; i < codeTexts.Count; i++)
        {
            string text = codeTexts[i];
            string filePath = Path.Combine(outputDir, $"barcode_{i + 1}.jpeg");

            // Initialize the barcode generator with Code128 symbology and the current text.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, text))
            {
                // Prevent exceptions for invalid code texts; they will be rendered as is.
                generator.Parameters.Barcode.ThrowExceptionWhenCodeTextIncorrect = false;

                // Save the generated barcode as a JPEG file.
                generator.Save(filePath, BarCodeImageFormat.Jpeg);
            }

            Console.WriteLine($"Saved barcode to: {filePath}");
        }

        Console.WriteLine("Batch barcode generation completed.");
    }
}