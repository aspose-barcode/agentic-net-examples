// Title: Generate DataBar Expanded barcode and save as PNG
// Description: Demonstrates how to create a DataBar Expanded barcode using Aspose.BarCode, set the X‑dimension to 3 pixels, disable GS1‑only encoding, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of the BarcodeGenerator class with EncodeTypes to produce various symbologies. Typical use cases include creating product barcodes, inventory tags, and retail labels where DataBar Expanded is required. Developers often need to adjust visual parameters such as XDimension and control GS1 encoding options before exporting the barcode to common image formats like PNG.
// Prompt: Generate DataBar Expanded barcode using EncodeTypes.DatabarExpanded, set XDimension 3 pixels and disable AllowOnlyGS1Encoding, save PNG.
// Tags: databar expanded, barcode generation, png output, aspose.barcode, xdimension, gs1 encoding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DataBar Expanded barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DatabarExpanded.png");

        // Initialize the barcode generator with the desired symbology and data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DatabarExpanded, "(01)12345678901231"))
        {
            // Set the X-dimension (module width) to 3 pixels for higher resolution.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Allow encoding of non‑GS1 data by disabling the GS1‑only restriction.
            generator.Parameters.Barcode.DataBar.AllowOnlyGS1Encoding = false;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}