// Title: Generate DataBar Omnidirectional barcode and save as PNG
// Description: Demonstrates creating a DataBar Omnidirectional barcode using Aspose.BarCode, setting XDimension to 2 pixels, and saving the image as PNG.
// Category-Description: This example belongs to the barcode generation category of Aspose.BarCode. It shows how to use the BarcodeGenerator class with EncodeTypes.DatabarOmniDirectional to produce a DataBar Omnidirectional symbology, configure visual parameters such as XDimension, and export the result to a PNG file. Developers working on product labeling, inventory tracking, or retail applications often need to generate high‑density barcodes programmatically, and this snippet illustrates the typical steps required.
// Prompt: Generate DataBar Omnidirectional barcode using EncodeTypes.DatabarOmniDirectional with XDimension 2 pixels, save PNG.
// Tags: databar, omnidirectional, barcode, generation, png, xdimension, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DataBar Omnidirectional barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Creates the barcode, configures XDimension, saves to file, and writes the output path to console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DatabarOmniDirectional.png");

        // Initialize the barcode generator with the desired symbology and data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DatabarOmniDirectional, "(01)12345678901231"))
        {
            // Set the X-dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}