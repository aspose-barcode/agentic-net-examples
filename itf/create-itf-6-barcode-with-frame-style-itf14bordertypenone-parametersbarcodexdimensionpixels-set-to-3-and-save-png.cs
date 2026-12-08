// Title: Generate ITF‑6 Barcode with No Border and Custom X‑Dimension
// Description: Demonstrates creating an ITF‑6 barcode, setting the X‑dimension to 3 pixels, disabling the border, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.ITF6. It shows typical configuration of barcode parameters such as XDimension and border style, which developers often need when producing compact numeric barcodes for inventory, shipping, or retail labeling. The snippet is useful for anyone looking to quickly generate barcode images in .NET applications.
// Prompt: Create ITF‑6 barcode with frame style ITF14BorderType.None, Parameters.Barcode.XDimension.Pixels set to 3, and save PNG.
// Tags: itf6, barcode, generation, png, aspose.barcode, xdimension, border, none

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an ITF‑6 barcode with no border and a custom X‑dimension,
/// then saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF6_NoneBorder.png");

        // Initialize the barcode generator for ITF‑6 symbology with the data "123456".
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.ITF6, "123456"))
        {
            // Set the X‑dimension (module width) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Disable the border around the barcode by setting the border type to None.
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.None;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"ITF‑6 barcode saved to: {outputPath}");
    }
}