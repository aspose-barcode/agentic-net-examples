// Title: Generate Structured Append Sequence of MaxiCode Barcodes
// Description: Demonstrates how to create a series of eight MaxiCode barcodes using Structured Append mode, assigning each a unique identifier and saving them as PNG images.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on structured append operations for MaxiCode symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and MaxiCode parameters to produce linked barcode sequences, a common requirement for packaging and logistics applications where multiple barcodes need to be read as a single data set.
// Prompt: Create structured append sequence of eight barcodes, assign StructuredAppendModeBarcodeId 1‑8, generate each image, and store in a folder.
// Tags: maxicode, structured-append, barcode-generation, image-output, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates a structured append sequence of eight MaxiCode barcodes,
/// assigns each a unique StructuredAppendModeBarcodeId, and saves them as PNG files.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates an output folder, configures each barcode,
    /// and writes the images to disk.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary output folder for the generated images
        string outputFolder = Path.Combine(Path.GetTempPath(), "MaxiCodeStructuredAppend_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Common code text that will be encoded in every barcode
        const string codeText = "Aspose.MaxiCode.Sample";

        // Total number of barcodes in the structured append sequence
        const int totalCount = 8;

        // Generate each barcode in the sequence
        for (int i = 1; i <= totalCount; i++)
        {
            // Initialize the generator for MaxiCode with the shared code text
            using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codeText))
            {
                // Optional: set the module size (pixel dimension) for better readability
                generator.Parameters.Barcode.XDimension.Pixels = 10;

                // Configure structured append settings:
                // - Total count of barcodes in the sequence
                // - Unique identifier for the current barcode
                generator.Parameters.Barcode.MaxiCode.StructuredAppendModeBarcodesCount = totalCount;
                generator.Parameters.Barcode.MaxiCode.StructuredAppendModeBarcodeId = i;

                // Build the file name and save the barcode image as PNG
                string filePath = Path.Combine(outputFolder, $"MaxiCode_{i}.png");
                generator.Save(filePath, BarCodeImageFormat.Png);

                // Inform the user about the saved file
                Console.WriteLine($"Saved barcode {i} to {filePath}");
            }
        }

        // Indicate that all barcodes have been successfully generated
        Console.WriteLine("All barcodes generated.");
    }
}