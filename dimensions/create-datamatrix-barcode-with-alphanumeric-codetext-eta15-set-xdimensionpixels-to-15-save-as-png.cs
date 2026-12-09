// Title: Generate DataMatrix Barcode and Save as PNG
// Description: Demonstrates creating a DataMatrix barcode with alphanumeric text, configuring its X-dimension, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.DataMatrix. Typical use cases include generating machine-readable DataMatrix symbols for inventory, shipping, or tracking applications. Developers often need to adjust visual parameters such as XDimension and export the barcode to common image formats like PNG.
// Prompt: Create a DataMatrix barcode with alphanumeric CodeText "ETA15", set XDimension.Pixels to 15, save as PNG.
// Tags: datamatrix, barcode, generation, png, aspose.barcode, xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DataMatrix barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a DataMatrix barcode with code text "ETA15", sets the X-dimension to 15 pixels,
    /// and writes the resulting image to the current directory.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DataMatrix.png");

        // Initialize the barcode generator for DataMatrix symbology with the specified code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "ETA15"))
        {
            // Configure the X-dimension (module size) to 15 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 15f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}