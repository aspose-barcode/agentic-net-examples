// Title: Generate GS1 Code128 Barcode and Save as PNG
// Description: Demonstrates creating a GS1 Code128 barcode with a specific code text and X‑dimension, then saving it as a PNG image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to use the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce product‑level barcodes such as GS1 Code128. Typical use cases include creating labels for inventory, retail, and logistics where precise symbology settings and image output formats are required. Developers often need to adjust visual parameters like XDimension and export the result to common image types.
// Prompt: Create a GS1 Code128 barcode with CodeText "(01)55555555555555" XDimension.Pixels 7 and save PNG.
// Tags: gs1code128, barcode generation, png, aspose.barcode, xdimension, code128

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Code128 barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated barcode image.
        string outputPath = "gs1code128.png";

        // Initialize the barcode generator with the GS1 Code128 symbology and the required code text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1Code128, "(01)55555555555555"))
        {
            // Set the X-dimension (module width) to 7 pixels for higher resolution.
            generator.Parameters.Barcode.XDimension.Pixels = 7f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output a confirmation message indicating where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}