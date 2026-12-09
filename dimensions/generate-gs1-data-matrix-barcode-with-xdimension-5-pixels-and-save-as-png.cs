// Title: Generate GS1 Data Matrix barcode with custom XDimension
// Description: Demonstrates creating a GS1 Data Matrix barcode, setting its X-dimension to 5 pixels, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension for GS1 Data Matrix symbology. It uses the BarcodeGenerator class and related parameter objects to customize output, a common task for developers needing high‑resolution machine‑readable codes for packaging or inventory systems.
// Prompt: Generate a GS1 Data Matrix barcode with XDimension 5 pixels and save as PNG.
// Tags: gs1datamatrix, xdimension, png, barcode generation, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 Data Matrix barcode with a specific X-dimension and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures X-dimension, saves the image, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1datamatrix.png");

        // Define the barcode content using GS1 Application Identifier (01) and a sample GTIN
        string codeText = "(01)12345678901231";

        // Initialize the barcode generator for GS1 Data Matrix symbology with the specified text
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, codeText))
        {
            // Set the X-dimension (module size) to 5 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Save the generated barcode as a PNG image to the output path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"GS1 Data Matrix barcode saved to: {outputPath}");
    }
}