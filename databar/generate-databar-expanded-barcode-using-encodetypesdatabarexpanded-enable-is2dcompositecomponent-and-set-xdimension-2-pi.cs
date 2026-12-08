// Title: Generate DataBar Expanded barcode and save as PNG
// Description: Demonstrates creating a DataBar Expanded barcode with a 2‑pixel X‑dimension, enabling the 2D composite component, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as XDimension and composite components using the BarcodeGenerator class. Typical use cases include creating high‑density linear barcodes for retail or inventory systems where DataBar Expanded symbology is required. Developers often need to adjust size, enable composite data, and export the barcode image in various formats.
// Prompt: Generate DataBar Expanded barcode using EncodeTypes.DatabarExpanded, enable Is2DCompositeComponent and set XDimension 2 pixels, save PNG.
// Tags: databar expanded, barcode generation, xdimension, composite component, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a DataBar Expanded barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, configures the barcode generator,
    /// and saves the generated barcode image.
    /// </summary>
    static void Main()
    {
        // Determine output folder path and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "DatabarExpanded.png");

        // Initialize the barcode generator with DataBar Expanded symbology and sample data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DatabarExpanded, "(01)12345678901231"))
        {
            // Set the X-dimension to 2 pixels for higher density
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Enable the 2D composite component for the DataBar barcode
            generator.Parameters.Barcode.DataBar.Is2DCompositeComponent = true;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}