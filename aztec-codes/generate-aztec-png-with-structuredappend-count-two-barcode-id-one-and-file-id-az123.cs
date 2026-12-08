// Title: Generate Aztec barcode with structured append and save as PNG
// Description: Demonstrates creating an Aztec barcode with structured-append settings (count, ID, file ID) and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure Aztec symbology parameters such as Structured Append. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical use cases include encoding multiple related barcodes in a single image for batch scanning or linking data across barcodes.
// Prompt: Generate an Aztec PNG with structured-append count two, barcode ID one and file ID "AZ123".
// Tags: aztec, structured-append, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an Aztec barcode with structured-append settings and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, configures barcode parameters, and saves the image.
    /// </summary>
    static void Main()
    {
        // Determine output directory path and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG file
        string outputPath = Path.Combine(outputDir, "AztecStructuredAppend.png");

        // Initialize barcode generator for Aztec symbology with sample data
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.Aztec, "Sample"))
        {
            // Set pixel size of the barcode modules
            gen.Parameters.Barcode.XDimension.Pixels = 10;

            // Configure Structured Append properties
            gen.Parameters.Barcode.Aztec.StructuredAppendBarcodesCount = 2; // total number of barcodes in the sequence
            gen.Parameters.Barcode.Aztec.StructuredAppendBarcodeId = 1;    // position of this barcode in the sequence
            gen.Parameters.Barcode.Aztec.StructuredAppendFileId = "AZ123"; // identifier for the group of barcodes

            // Save the barcode image as PNG
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}