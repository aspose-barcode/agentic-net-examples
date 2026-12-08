// Title: Batch generation of Aztec barcodes with custom text spacing
// Description: Demonstrates how to generate multiple Aztec barcodes and set the human‑readable text spacing to 2.5 pixels, improving readability.
// Category-Description: Shows Aspose.BarCode barcode generation for batch processing, focusing on the BarcodeGenerator class and its Parameters.Barcode.CodeTextParameters settings. Typical use cases include creating sets of barcodes with consistent visual layout, adjusting text position and spacing, and exporting to image formats such as PNG. Developers working with barcode rendering often need to fine‑tune text appearance for better scanning and user experience.
// Prompt: Set barcode text spacing to 2.5 pixels for a batch of Aztec barcodes to improve readability.
// Tags: aztec, barcode, text-spacing, batch, png, generation, code-text-parameters, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a batch of Aztec barcodes, applying a custom text spacing of 2.5 pixels.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary folder, generates barcodes for a list of sample texts,
    /// configures text spacing, and saves each barcode as a PNG image.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the batch
        string batchFolder = Path.Combine(Path.GetTempPath(), "AztecBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(batchFolder);

        // Sample data for the batch
        List<string> texts = new List<string>
        {
            "Sample 1",
            "Example 2",
            "Test 3",
            "Demo 4",
            "Aztec 5"
        };

        // Generate Aztec barcodes with text spacing set to 2.5 pixels
        foreach (string txt in texts)
        {
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, txt))
            {
                // Set spacing between barcode and human‑readable text (in pixels)
                generator.Parameters.Barcode.CodeTextParameters.Space.Pixels = 2.5f;

                // Optional: place text below the barcode
                generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

                // Build the output file path, replacing spaces with underscores for a valid filename
                string filePath = Path.Combine(batchFolder, $"Aztec_{txt.Replace(' ', '_')}.png");

                // Save the barcode image in PNG format
                generator.Save(filePath, BarCodeImageFormat.Png);
                Console.WriteLine($"Generated: {filePath}");
            }
        }

        Console.WriteLine("Batch generation completed.");
    }
}