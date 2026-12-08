// Title: Generate ITF‑6 barcode with custom X‑dimension and outer frame border, save as PNG
// Description: This example creates an ITF‑6 barcode, sets the X‑dimension to 5 pixels, applies an outer frame border, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class. It covers setting barcode parameters such as XDimension and border style, encoding an ITF‑6 symbology, and exporting the result to a PNG image. Typical use cases include creating compact numeric barcodes for product labeling, inventory tracking, and packaging. Developers working with barcode creation often need to customize visual properties and output formats, which this example illustrates.
// Prompt: Generate ITF‑6 barcode, set Parameters.Barcode.XDimension.Pixels to 5, frame style ITF14BorderType.FrameOut, and save PNG.
// Tags: itf6, barcode, generation, png, xdimension, border, aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an ITF‑6 barcode with specific visual settings and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "ITF6.png";

        // Initialize the barcode generator with ITF‑6 symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF6, "123456"))
        {
            // Set the X‑dimension (module width) to 5 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Apply an outer frame border to the barcode.
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.FrameOut;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}