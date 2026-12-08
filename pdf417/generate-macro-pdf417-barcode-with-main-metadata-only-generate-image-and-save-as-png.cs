// Title: Generate Macro PDF417 barcode and save as PNG
// Description: Demonstrates creating a Macro PDF417 barcode with main metadata, rendering it to an image, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.MacroPdf417. It shows setting barcode parameters such as X‑dimension, column count, and macro file/segment IDs, then saving the barcode as an image. Developers working with high‑capacity 2‑D barcodes for document automation often need to generate Macro PDF417 symbols and export them to common image formats.
// Prompt: Generate a Macro PDF417 barcode with main metadata only, generate image, and save as PNG.
// Tags: macro pdf417, barcode generation, image output, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Macro PDF417 barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures parameters, and writes the PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists
        string outputDir = Path.Combine(Environment.CurrentDirectory, "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the PNG file
        string outputPath = Path.Combine(outputDir, "MacroPdf417.png");

        // Initialize the barcode generator with MacroPdf417 symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.MacroPdf417, "SampleData"))
        {
            // Set the X dimension (module width) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure the number of columns for the PDF417 barcode
            generator.Parameters.Barcode.Pdf417.Columns = 4;

            // Set macro PDF417 main metadata: file ID and segment ID
            generator.Parameters.Barcode.Pdf417.MacroPdf417FileID = 12345678;
            generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentID = 0;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Macro PDF417 barcode saved to: {outputPath}");
    }
}