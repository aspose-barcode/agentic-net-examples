// Title: Generate Macro PDF417 Barcode with Optional Metadata
// Description: Demonstrates creating a Macro PDF417 barcode, setting optional metadata fields for segment count and file name, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on Macro PDF417 symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and PDF417 parameters such as MacroPdf417SegmentsCount and MacroPdf417FileName. Developers often need to embed additional file information in Macro PDF417 barcodes for batch processing or document tracking.
// Prompt: Add optional Macro PDF417 metadata fields MacroPdf417SegmentsCount and MacroPdf417FileName before generating PNG barcode.
// Tags: macro pdf417, barcode generation, png output, aspose.barcode, metadata

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Macro PDF417 barcode with optional metadata fields and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output directory, configures the barcode generator,
    /// sets Macro PDF417 metadata, saves the image, and writes the result path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "MacroPdf417Optional.png");

        // Ensure the directory for the output file exists.
        string dir = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }

        // Initialize the barcode generator for Macro PDF417 with sample data.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.MacroPdf417, "SampleData"))
        {
            // Set visual parameters: X-dimension in pixels.
            gen.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure PDF417-specific settings.
            gen.Parameters.Barcode.Pdf417.Columns = 4;

            // Add optional Macro PDF417 metadata fields.
            gen.Parameters.Barcode.Pdf417.MacroPdf417SegmentsCount = 2;
            gen.Parameters.Barcode.Pdf417.MacroPdf417FileName = "example.txt";

            // Save the generated barcode as a PNG image.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}