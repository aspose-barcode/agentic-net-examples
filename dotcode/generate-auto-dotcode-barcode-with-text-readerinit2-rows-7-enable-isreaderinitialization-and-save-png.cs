// Title: Generate Auto DotCode Barcode with Reader Initialization
// Description: Creates a DotCode barcode with the text 'ReaderInit2', sets 7 rows, enables reader initialization, and saves it as a PNG file.
// Category-Description: This example demonstrates how to use Aspose.BarCode to generate DotCode barcodes. It shows configuring barcode parameters such as row count, reader initialization flag, and image dimensions via the BarcodeGenerator and its parameter classes. Developers needing to produce customized 2D barcodes for labeling, tracking, or data encoding can follow this pattern to create and export barcodes in common image formats.
// Prompt: Generate an Auto DotCode barcode with text 'ReaderInit2', rows 7, enable IsReaderInitialization, and save PNG.
// Tags: dotcode, barcode generation, png, readerinitialization, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DotCode barcode with specific settings and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeReaderInit.png");

        // Create a BarcodeGenerator for DotCode symbology with the desired text.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.DotCode, "ReaderInit2"))
        {
            // Set the number of rows in the DotCode matrix to 7.
            gen.Parameters.Barcode.DotCode.Rows = 7;

            // Enable the reader initialization feature for the generated barcode.
            gen.Parameters.Barcode.DotCode.IsReaderInitialization = true;

            // Define the X-dimension (module size) in pixels; here set to 5 pixels.
            gen.Parameters.Barcode.XDimension.Pixels = 5;

            // Save the generated barcode as a PNG image to the specified path.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}