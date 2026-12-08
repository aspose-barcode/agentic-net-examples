// Title: Generate Australia Post barcode with CTable encoding and custom dimensions
// Description: Demonstrates creating an Australia Post barcode using CTable encoding, setting XDimension and BarHeight in pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.AustraliaPost. It illustrates typical use cases such as configuring barcode appearance (XDimension, BarHeight) and selecting specific encoding tables (CTable) before exporting to common image formats like PNG. Developers working with postal barcodes often need these settings to meet carrier specifications.
// Prompt: Generate an Australia Post barcode using CTable encoding, set XDimension.Pixels and BarHeight.Pixels, and save as PNG.
// Tags: australia post,barcode,generation,ctable,xdimension,barheight,png,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an Australia Post barcode using CTable encoding,
/// custom X‑dimension and bar height, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures dimensions, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AustraliaPostCTable.png");

        // Initialize the barcode generator with Australia Post symbology and sample data.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.AustraliaPost, "6201234567ASPOSE"))
        {
            // Set the X dimension (module width) in pixels.
            gen.Parameters.Barcode.XDimension.Pixels = 4f;

            // Set the bar height in pixels.
            gen.Parameters.Barcode.BarHeight.Pixels = 50f;

            // Specify CTable encoding for the Australian Post barcode.
            gen.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.CTable;

            // Save the generated barcode as a PNG image.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}