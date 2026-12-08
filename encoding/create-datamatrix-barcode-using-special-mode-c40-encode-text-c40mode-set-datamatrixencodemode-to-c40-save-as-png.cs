// Title: Create DataMatrix barcode with C40 encoding mode
// Description: Demonstrates generating a DataMatrix barcode using the C40 encoding mode and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure DataMatrix specific parameters such as EncodeMode. It shows usage of BarcodeGenerator, EncodeTypes, DataMatrixEncodeMode, and BarCodeImageFormat classes, which are commonly needed when developers need to produce DataMatrix barcodes with specialized encoding for compact text representation.
// Prompt: Create a DataMatrix barcode using special mode C40, encode text "C40MODE", set DataMatrix.EncodeMode to C40, save as PNG.
// Tags: datamatrix, c40, barcode generation, png, aspose.barcode, encode mode

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a DataMatrix barcode using the C40 encoding mode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures C40 mode, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrixC40.png");

        // Initialize the barcode generator for DataMatrix with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "C40MODE"))
        {
            // Optional: set the size of each module (pixel) in the barcode.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Configure the DataMatrix encoding mode to C40 for efficient text representation.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.C40;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}