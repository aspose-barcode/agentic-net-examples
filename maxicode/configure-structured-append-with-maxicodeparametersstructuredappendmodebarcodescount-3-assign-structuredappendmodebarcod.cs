// Title: Generate Multiple MaxiCode Barcodes Using Structured Append
// Description: Demonstrates how to configure Structured Append for MaxiCode barcodes, assign unique IDs, and save each part as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode structured append operations category. It shows how to use the MaxiCodeParameters class to set the total number of barcodes in a structured append sequence and assign individual barcode IDs. Developers working with high‑capacity 2‑D symbologies such as MaxiCode can use this pattern to split data across multiple symbols, a common requirement in logistics and shipping applications.
// Prompt: Configure Structured Append with MaxiCodeParameters.StructuredAppendModeBarcodesCount = 3, assign StructuredAppendModeBarcodeId values, generate each barcode, and save as PNG files.
// Tags: maxicode, structured-append, png, aspose.barcode, barcode-generation, 2d-symbology

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a series of MaxiCode barcodes using Structured Append.
/// Each barcode receives a unique ID and is saved as an individual PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates three MaxiCode symbols, configures Structured Append parameters,
    /// and writes the resulting images to the Output folder.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working folder.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        // Ensure the directory exists before attempting to write files.
        Directory.CreateDirectory(outputDir);

        // Total number of barcodes that will participate in the Structured Append sequence.
        const int totalBarcodes = 3;
        // The data to encode in each MaxiCode symbol.
        string codeText = "Sample MaxiCode";

        // Loop through each barcode index, create the generator, configure Structured Append, and save.
        for (int i = 1; i <= totalBarcodes; i++)
        {
            // Initialize the barcode generator for MaxiCode with the same text for all parts.
            using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codeText))
            {
                // Set the total count of barcodes in the Structured Append group.
                generator.Parameters.Barcode.MaxiCode.StructuredAppendModeBarcodesCount = totalBarcodes;
                // Assign a unique identifier for the current barcode within the group.
                generator.Parameters.Barcode.MaxiCode.StructuredAppendModeBarcodeId = i;

                // Build the full file path for the PNG image of the current barcode.
                string filePath = Path.Combine(outputDir, $"MaxiCode_{i}.png");
                // Save the generated barcode image in PNG format.
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
        }
    }
}