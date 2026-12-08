// Title: Generate Australia Post FCC 59 Barcode and Save as PNG
// Description: Demonstrates creating an Australia Post barcode using the FCC 59 format, setting the X‑dimension to 2 pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.AustraliaPost. Typical use cases include generating shipping labels or postal barcodes for Australian postal services, where developers need to configure barcode dimensions and export images in common formats like PNG.
// Prompt: Create an Australia Post barcode using FCC 59, set XDimension.Pixels 2, and write PNG output.
// Tags: barcode generation, australia post, fcc59, xdimension, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an Australia Post FCC 59 barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures dimensions, and writes the image to a temporary file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system's temporary directory
        string outputPath = Path.Combine(Path.GetTempPath(), "AustraliaPostFCC59.png");

        // Define the barcode data: FCC 59 prefix followed by an 8‑digit sorting code (no customer info)
        string codeText = "5901234567";

        // Initialize the barcode generator with Australia Post symbology and the specified data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, codeText))
        {
            // Set the X‑dimension (module width) to 2 pixels for higher resolution
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode as a PNG image to the output path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the PNG file has been saved
        Console.WriteLine($"Australia Post barcode saved to: {outputPath}");
    }
}