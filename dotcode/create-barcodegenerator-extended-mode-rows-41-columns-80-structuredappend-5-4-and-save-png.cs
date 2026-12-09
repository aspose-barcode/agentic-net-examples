// Title: Generate a DotCode barcode with custom size and Structured Append, then save as PNG
// Description: This example demonstrates how to generate a DotCode barcode in Extended mode with custom rows, columns, and Structured Append settings, and save it as a PNG image.
// Category-Description: Shows Aspose.BarCode barcode generation for 2‑D symbologies. It uses BarcodeGenerator, EncodeTypes, and DotCode parameters to configure encoding mode, size, and structured append. Developers creating high‑density DotCode symbols for inventory or tracking can reference this pattern to customize barcode layout and export images.
// Prompt: Create a BarcodeGenerator, Extended mode, rows 41, columns 80, StructuredAppend 5/4, and save PNG.
// Tags: dotcode, barcode-generation, png, aspose-barcodes, dotcode-parameters

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a DotCode barcode with specific parameters and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path where the PNG image will be saved.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "dotcode.png");

        // Initialize the BarcodeGenerator for DotCode symbology with sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "Sample Text"))
        {
            // Set the encoding mode to Extended for higher data capacity.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended;

            // Configure the barcode dimensions: 41 rows and 80 columns.
            generator.Parameters.Barcode.DotCode.Rows = 41;
            generator.Parameters.Barcode.DotCode.Columns = 80;

            // Set Structured Append parameters: total of 5 barcodes, this is barcode ID 4.
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 5;
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 4;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}