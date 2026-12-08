// Title: Generate DataBar Expanded barcode and save as PNG
// Description: Creates a DataBar Expanded barcode using Aspose.BarCode, sets X-dimension to 2 pixels, enforces GS1 encoding, and saves the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DatabarExpanded. It shows typical steps such as configuring barcode parameters (XDimension, GS1 encoding) and saving the result in a common image format. Developers working with product identification, retail, or inventory systems often need to generate GS1‑compliant DataBar barcodes for packaging and scanning applications.
// Prompt: Generate DataBar Expanded barcode using EncodeTypes.DatabarExpanded, set XDimension 2 pixels and enable AllowOnlyGS1Encoding, save PNG.
// Tags: databar expanded, barcode generation, png, aspose.barcode, xdimension, gs1 encoding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DataBar Expanded barcode with specific settings and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path where the PNG image will be saved.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DatabarExpanded.png");

        // Initialize the barcode generator for DataBar Expanded symbology with an empty initial code text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DatabarExpanded, ""))
        {
            // Set the GS1-formatted code text to be encoded.
            generator.CodeText = "(01)12345678901231";

            // Configure the X-dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Restrict encoding to GS1-compliant characters only.
            generator.Parameters.Barcode.DataBar.AllowOnlyGS1Encoding = true;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DataBar Expanded barcode saved to: {outputPath}");
    }
}