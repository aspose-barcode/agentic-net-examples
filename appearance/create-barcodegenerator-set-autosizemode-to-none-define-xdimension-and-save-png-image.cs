// Title: Generate Code128 Barcode PNG with Fixed X-Dimension
// Description: Demonstrates how to create a Code128 barcode, disable auto‑sizing, set a custom X‑dimension, and save the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator and its Parameters to control barcode appearance. Typical use cases include generating barcodes for product labeling, inventory tracking, or shipping, where precise sizing is required. Developers often need to set AutoSizeMode, XDimension, and choose an output format such as PNG, JPEG, or BMP.
// Prompt: Create a BarcodeGenerator, set AutoSizeMode to None, define XDimension, and save PNG image.
// Tags: code128, barcode generation, autosizemode, xdimension, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode image with a fixed X‑dimension and saves it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build a temporary file path for the output PNG image.
        string outputPath = Path.Combine(Path.GetTempPath(), "barcode.png");

        // Create a BarcodeGenerator for Code128 symbology with the data "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Disable automatic sizing so we can control dimensions manually.
            generator.Parameters.AutoSizeMode = AutoSizeMode.None;

            // Set the X‑dimension (module width) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Save the generated barcode as a PNG file to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode image saved to: {outputPath}");
    }
}