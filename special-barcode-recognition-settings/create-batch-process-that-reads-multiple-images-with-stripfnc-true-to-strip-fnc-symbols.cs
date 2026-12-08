// Title: Batch barcode reading with StripFNC enabled
// Description: Demonstrates how to generate several Code128 barcode images, read them in a batch, and strip FNC symbols during recognition.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader for decoding them, highlighting the StripFNC setting to remove function characters. Developers working with bulk barcode processing, quality checks, or data sanitization often need to generate test images and read them while ignoring FNC symbols, making this pattern a common building block in automated workflows.
// Prompt: Create a batch process that reads multiple images with StripFNC true to strip FNC symbols.
// Tags: barcode, batch, stripfnc, code128, generation, recognition, image, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Provides a sample that generates a set of barcode images and reads them back
/// with the StripFNC option enabled to remove function characters from the decoded text.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates sample barcodes, reads them in a batch
    /// while stripping FNC symbols, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // 1. Create a unique temporary folder to hold the batch of images.
        // --------------------------------------------------------------------
        string batchFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(batchFolder);

        // --------------------------------------------------------------------
        // 2. Generate sample barcode images (Code128) and collect their paths.
        // --------------------------------------------------------------------
        List<string> imageFiles = new List<string>();
        for (int i = 1; i <= 5; i++)
        {
            string codeText = $"Sample{i}";
            string imagePath = Path.Combine(batchFolder, $"barcode{i}.png");

            // Use BarcodeGenerator to create a PNG image for each sample text.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 2f;
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }

            imageFiles.Add(imagePath);
        }

        // --------------------------------------------------------------------
        // 3. Batch read the generated images with StripFNC set to true.
        // --------------------------------------------------------------------
        foreach (string file in imageFiles)
        {
            if (!File.Exists(file))
            {
                Console.WriteLine($"File not found: {file}");
                continue;
            }

            try
            {
                // Initialize the reader for Code128 barcodes.
                using (var reader = new BarCodeReader(file, DecodeType.Code128))
                {
                    // Enable stripping of FNC symbols from the decoded text.
                    reader.BarcodeSettings.StripFNC = true;

                    // Iterate over all detected barcodes in the image.
                    foreach (var result in reader.ReadBarCodes())
                    {
                        Console.WriteLine($"File: {Path.GetFileName(file)} | Type: {result.CodeTypeName} | Text: {result.CodeText}");
                    }
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error reading '{file}': {ex.Message}");
            }
        }

        // --------------------------------------------------------------------
        // 4. Optional cleanup of temporary files and folder.
        // --------------------------------------------------------------------
        try
        {
            foreach (var file in imageFiles)
            {
                if (File.Exists(file))
                    File.Delete(file);
            }

            if (Directory.Exists(batchFolder))
                Directory.Delete(batchFolder);
        }
        catch
        {
            // Suppress any cleanup exceptions to avoid breaking the example flow.
        }
    }
}