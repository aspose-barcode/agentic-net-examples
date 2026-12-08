// Title: Generate ITF‑6 barcode with custom XDimension and border thickness
// Description: Demonstrates creating an ITF‑6 barcode, setting the X‑dimension to 2 pixels and border thickness to 10 pixels, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode appearance using the Parameters.Barcode and Parameters.Barcode.ITF properties. Typical use cases include customizing size and border for ITF‑6 barcodes in inventory or packaging applications. Developers often need to adjust XDimension and border settings to meet scanning requirements.
// Prompt: Create ITF‑6 barcode with Parameters.Barcode.XDimension.Pixels set to 2, ITFParameters.BorderThickness.Pixels set to 10, and save PNG.
// Tags: itf-6, barcode generation, png, xdimension, border thickness, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an ITF‑6 barcode with specific visual parameters
/// and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Creates the output folder, configures the barcode generator,
    /// sets XDimension and border thickness, saves the image, and writes the result path.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working directory.
        string outputDir = Path.Combine(Environment.CurrentDirectory, "output");

        // Ensure the output directory exists.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the generated PNG file.
        string outputPath = Path.Combine(outputDir, "ITF6Barcode.png");

        // Initialize the barcode generator for ITF‑6 symbology with the data "123456".
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.ITF6, "123456"))
        {
            // Set the X‑dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Set the border thickness for ITF‑6 to 10 pixels.
            generator.Parameters.Barcode.ITF.BorderThickness.Pixels = 10f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"ITF-6 barcode saved to: {outputPath}");
    }
}