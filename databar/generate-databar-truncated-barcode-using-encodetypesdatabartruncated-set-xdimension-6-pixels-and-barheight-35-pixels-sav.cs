// Title: Generate DataBar Truncated barcode and save as PNG
// Description: Demonstrates creating a DataBar Truncated barcode using Aspose.BarCode, configuring XDimension and BarHeight, and saving the image as PNG.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DatabarTruncated. Typical use cases include generating retail product barcodes for packaging or point‑of‑sale systems. Developers often need to set size parameters such as XDimension and BarHeight to meet printing specifications.
// Prompt: Generate DataBar Truncated barcode using EncodeTypes.DatabarTruncated, set XDimension 6 pixels and BarHeight 35 pixels, save PNG.
// Tags: databar, truncated, barcode, generation, xdimension, barheight, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DataBar Truncated barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures dimensions, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DatabarTruncated.png");

        // Initialize the barcode generator with the DataBar Truncated symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.DatabarTruncated, "(01)12345678901231"))
        {
            // Set the X-dimension (module width) to 6 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 6f;

            // Set the barcode height to 35 pixels
            generator.Parameters.Barcode.BarHeight.Pixels = 35f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"DataBar Truncated barcode saved to: {outputPath}");
    }
}