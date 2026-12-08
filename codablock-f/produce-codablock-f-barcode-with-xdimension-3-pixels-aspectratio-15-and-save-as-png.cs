// Title: Generate Codablock‑F barcode with custom dimensions and save as PNG
// Description: Demonstrates how to create a Codablock‑F barcode, set its X‑dimension to 3 pixels and aspect ratio to 15, and export it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and barcode parameter settings such as XDimension and Codablock aspect ratio. Typical use cases include creating high‑density 2‑D barcodes for packaging, inventory, or document tracking where precise size control is required. Developers often need to customize barcode dimensions before saving to common image formats.
// Prompt: Produce a Codablock‑F barcode with XDimension 3 pixels, AspectRatio 15, and save as PNG.
// Tags: codablock-f, barcode generation, xdimension, aspectratio, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a Codablock‑F barcode with custom dimensions and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures dimensions, saves the image, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CodablockF.png");

        // Initialize the barcode generator with CodablockF symbology and sample text.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.CodablockF, "Sample Text"))
        {
            // Set the X dimension (module width) to 3 pixels.
            gen.Parameters.Barcode.XDimension.Pixels = 3;

            // Configure the Codablock‑F specific aspect ratio to 15.
            gen.Parameters.Barcode.Codablock.AspectRatio = 15;

            // Save the generated barcode as a PNG image to the specified path.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Codablock-F barcode saved to: {outputPath}");
    }
}