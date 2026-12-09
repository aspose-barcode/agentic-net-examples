// Title: Generate DotCode PNG with Reader Initialization and Structured Append
// Description: Creates a DotCode barcode image in PNG format, enabling reader initialization and configuring structured append with two barcodes and a specific barcode ID.
// Category-Description: This example demonstrates how to use Aspose.BarCode's generation API to produce a DotCode symbology image. It showcases the BarcodeGenerator class, EncodeTypes enumeration, and various barcode parameters such as XDimension, IsReaderInitialization, and StructuredAppend settings. Typical use cases include creating machine-readable tags for inventory, packaging, or tracking where multiple linked barcodes are required.
// Prompt: Generate a DotCode PNG with IsReaderInitialization enabled and structured-append count two with barcode ID one.
// Tags: dotcode, barcode, generation, png, isreaderinitialization, structuredappend, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DotCode barcode image with reader initialization and structured append settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates and saves a DotCode PNG file.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DotCode.png");

        // Initialize the barcode generator for DotCode symbology with sample text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "Sample"))
        {
            // Set the X-dimension (module size) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            // Enable reader initialization to allow the barcode to be read without prior configuration.
            generator.Parameters.Barcode.DotCode.IsReaderInitialization = true;

            // Configure structured append: set the total number of barcodes in the sequence.
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 2;

            // Assign a specific barcode ID for this structured append segment.
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 1;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}