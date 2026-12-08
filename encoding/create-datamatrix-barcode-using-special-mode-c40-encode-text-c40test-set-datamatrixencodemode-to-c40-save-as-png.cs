// Title: Generate DataMatrix barcode with C40 encoding and save as PNG
// Description: Demonstrates how to create a DataMatrix barcode using the C40 encoding mode, set the X‑dimension, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and DataMatrixEncodeMode to produce DataMatrix symbols. Typical use cases include encoding compact text for inventory, labeling, or tracking applications where C40 mode reduces symbol size. Developers often need to adjust dimensions, select encoding modes, and export barcodes to common image formats.
// Prompt: Create a DataMatrix barcode using special mode C40, encode text "C40TEST", set DataMatrix.EncodeMode to C40, save as PNG.
// Tags: datamatrix, c40, encode, png, aspose.barcodes, generation, barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DataMatrix barcode using C40 encoding and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrixC40.png");

        // Create a BarcodeGenerator for DataMatrix with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "C40TEST"))
        {
            // Set the X dimension (module size) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 6;

            // Configure the DataMatrix to use C40 encoding mode.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.C40;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}