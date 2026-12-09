// Title: Generate DataMatrix barcode and save as PNG
// Description: Demonstrates creating a DataMatrix barcode with alphanumeric text, configuring its module size, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DataMatrix. Typical use cases include generating machine-readable DataMatrix symbols for inventory, packaging, or tracking applications. Developers often need to set barcode parameters such as XDimension and export the result to common image formats like PNG.
// Prompt: Create a DataMatrix barcode with alphanumeric CodeText "BARCODETEST", set XDimension.Pixels to 7, save as PNG.
// Tags: datamatrix, barcode generation, png, aspose.barcode, aspose.barcode.generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates creating a DataMatrix barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates the barcode, configures its size, and writes the file.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrix.png");

        // Create a BarcodeGenerator for DataMatrix symbology with the desired text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "BARCODETEST"))
        {
            // Set the module (X) dimension to 7 pixels to control barcode size
            generator.Parameters.Barcode.XDimension.Pixels = 7f;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}