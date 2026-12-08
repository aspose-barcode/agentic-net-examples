// Title: Generate Australia Post Barcodes with NTable Encoding in Batch
// Description: Creates multiple Australia Post barcodes using NTable encoding, each with a unique payload, and saves them as PNG files.
// Category-Description: This example belongs to the Aspose.BarCode batch generation category, demonstrating how to use the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce a series of barcodes with custom encoding tables. Typical use cases include bulk creation of shipping labels, inventory tags, or any scenario where many barcodes with distinct data are required. Developers often need to configure dimensions, encoding types, and output formats programmatically, as shown here.
// Prompt: Generate a batch of Australia Post barcodes using NTable encoding, each with unique payload, and save PNG images.
// Tags: australia post, ntable, batch, barcode generation, png, aspose.barcode, encode types, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates batch generation of Australia Post barcodes using NTable encoding.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a temporary output folder, generates five barcodes with unique payloads,
    /// saves them as PNG files, and writes status messages to the console.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the generated barcode images.
        string outputFolder = Path.Combine(Path.GetTempPath(), "AustraliaPostBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Generate a series of 5 barcodes, each with a distinct payload.
        for (int i = 0; i < 5; i++)
        {
            // Build the 8‑digit sorting code (DPID) and optional 4‑digit customer info.
            string dpid = (10000000 + i).ToString("D8"); // 8‑digit sorting code
            string extra = i.ToString("D4"); // up to 4 digits of customer info (NTable allows digits)

            // Assemble the full code text: FCC (59) + DPID + optional NTable data.
            string codeText = "59" + dpid + extra; // FCC 59 + DPID + optional NTable data

            // Initialize the barcode generator with Australia Post symbology and the prepared payload.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, codeText))
            {
                // Configure visual parameters: module size and bar height.
                generator.Parameters.Barcode.XDimension.Pixels = 4f;
                generator.Parameters.Barcode.BarHeight.Pixels = 50f;

                // Set the encoding table to NTable for customer information interpretation.
                generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.NTable;

                // Define the output file path and save the barcode as a PNG image.
                string filePath = Path.Combine(outputFolder, $"AUPost_{i}.png");
                generator.Save(filePath, BarCodeImageFormat.Png);

                // Inform the user that the barcode has been saved.
                Console.WriteLine($"Saved barcode {i + 1} to: {filePath}");
            }
        }

        // Indicate that the batch generation process has finished.
        Console.WriteLine("Batch generation completed.");
    }
}