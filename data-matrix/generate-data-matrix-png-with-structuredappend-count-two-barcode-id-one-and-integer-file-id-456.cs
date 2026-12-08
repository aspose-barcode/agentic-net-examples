// Title: Generate Data Matrix barcode with Structured Append and save as PNG
// Description: This example creates a Data Matrix barcode using Aspose.BarCode, configures structured-append properties (count, ID, file ID), and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode generation of Data Matrix symbology with Structured Append support. The example utilizes the BarcodeGenerator class, EncodeTypes enumeration, and BarCodeImageFormat to produce linked barcodes that can be split across multiple symbols. Developers working with inventory, shipping, or document tracking often need to combine data across several barcodes; this snippet shows the typical setup for such scenarios.
// Prompt: Generate a Data Matrix PNG with structured-append count two, barcode ID one and integer file ID 456.
// Tags: data matrix, structured append, png, barcode generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a Data Matrix barcode with Structured Append settings
/// and save it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, applies Structured Append parameters,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system's temporary directory.
        string outputPath = Path.Combine(Path.GetTempPath(), "DataMatrixStructuredAppend.png");

        // Initialize the barcode generator for Data Matrix symbology with sample text.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample"))
        {
            // Set the module size (X-dimension) to 4 pixels for better readability.
            gen.Parameters.Barcode.XDimension.Pixels = 4;

            // Configure Structured Append properties:
            // - Total number of barcodes in the sequence.
            // - Identifier for this specific barcode within the sequence.
            // - File identifier used to link the barcodes.
            gen.Parameters.Barcode.DataMatrix.StructuredAppendBarcodesCount = 2;
            gen.Parameters.Barcode.DataMatrix.StructuredAppendBarcodeId = 1;
            gen.Parameters.Barcode.DataMatrix.StructuredAppendFileId = 456;

            // Save the generated barcode as a PNG image to the specified path.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Data Matrix barcode saved to: {outputPath}");
    }
}