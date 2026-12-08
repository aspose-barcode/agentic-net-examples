// Title: Hide captions for a batch of Code128 barcodes
// Description: This example generates several Code128 barcodes and disables both above‑ and below‑caption visibility.
// Category-Description: Shows how to use Aspose.BarCode.Generation.BarcodeGenerator to create barcodes in bulk while configuring global caption settings. The example covers creating a temporary output folder, iterating over a collection of data strings, setting CaptionParameters.Visible to false, and saving images in PNG format. Useful for developers who need to produce clean barcode images without human‑readable text in automated workflows.
// Prompt: Hide all captions for a batch of Code128 barcodes by setting CaptionParameters.Visible to false globally.
// Tags: code128, barcode, caption, hide, batch, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates batch generation of Code128 barcodes with captions hidden.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a temporary folder, generates barcodes for a set of strings,
    /// disables captions, and saves each image as PNG.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for the batch
        string batchFolder = Path.Combine(Path.GetTempPath(), "Code128Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(batchFolder);

        // Sample Code128 texts to encode
        string[] codeTexts = new string[]
        {
            "1234567890",
            "CODE128A",
            "AsposeBarCode",
            "9876543210",
            "Test123"
        };

        // Iterate over each text value and generate a barcode image
        foreach (string text in codeTexts)
        {
            // Initialize generator for Code128 with the current text
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, text))
            {
                // Hide both above and below captions
                generator.Parameters.CaptionAbove.Visible = false;
                generator.Parameters.CaptionBelow.Visible = false;

                // Build the full file path and save the barcode as PNG
                string filePath = Path.Combine(batchFolder, $"{text}.png");
                generator.Save(filePath, BarCodeImageFormat.Png);
                Console.WriteLine($"Generated barcode saved to: {filePath}");
            }
        }

        Console.WriteLine("Batch generation completed.");
    }
}