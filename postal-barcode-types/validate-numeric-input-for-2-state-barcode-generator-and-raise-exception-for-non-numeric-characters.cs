// Title: 2‑State Planet Barcode Generation with Numeric Validation
// Description: Demonstrates generating Planet (2‑state) barcodes from a set of strings while enforcing numeric-only input. Non‑numeric inputs trigger an exception.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Planet to create 2‑state barcodes. It shows configuring generator parameters such as ThrowExceptionWhenCodeTextIncorrect and XDimension, handling invalid code text, and saving images in PNG format. Developers working with barcode symbologies that require strict numeric data can use this pattern to validate input and manage errors.
// Prompt: Validate numeric input for a 2‑state barcode generator and raise an exception for non‑numeric characters.
// Tags: barcode, planet, numeric validation, exception handling, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates numeric validation for 2‑state Planet barcode generation using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates barcodes for a predefined list of inputs, saving valid barcodes as PNG files.
    /// Invalid (non‑numeric) inputs cause an exception due to ThrowExceptionWhenCodeTextIncorrect.
    /// </summary>
    static void Main()
    {
        // Input strings to process
        string[] inputs = { "123456", "12A34", "9876543210", "ABC", "" };

        // Create a unique temporary output directory
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Iterate over each input string
        for (int i = 0; i < inputs.Length; i++)
        {
            string code = inputs[i];
            Console.WriteLine($"Processing input: \"{code}\"");
            try
            {
                // Initialize generator for Planet (2‑state) barcode with current code text
                using (var generator = new BarcodeGenerator(EncodeTypes.Planet, code))
                {
                    // Enable strict numeric validation; will throw if code contains non‑numeric characters
                    generator.Parameters.Barcode.ThrowExceptionWhenCodeTextIncorrect = true;

                    // Set module (X‑dimension) size in pixels
                    generator.Parameters.Barcode.XDimension.Pixels = 4;

                    // Build output file path
                    string filePath = Path.Combine(outputDir, $"Planet_{i}.png");

                    // Save barcode image as PNG
                    generator.Save(filePath, BarCodeImageFormat.Png);
                    Console.WriteLine($"Barcode saved to {filePath}");
                }
            }
            catch (Exception ex)
            {
                // Output exception message for invalid inputs
                Console.WriteLine($"Exception: {ex.Message}");
            }
        }

        Console.WriteLine("Done.");
    }
}