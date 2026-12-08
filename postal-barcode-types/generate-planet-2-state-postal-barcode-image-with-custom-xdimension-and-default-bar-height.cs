// Title: Generate Planet 2‑state Postal Barcode with Custom XDimension
// Description: Creates a Planet 2‑state postal barcode image, applying a custom XDimension while using the default bar height.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to use the BarcodeGenerator class with EncodeTypes.Planet to produce postal barcodes. Typical use cases include creating shipping labels or mail sorting images where the Planet symbology is required. Developers often need to adjust visual parameters such as XDimension while relying on default dimensions for height.
// Prompt: Generate a Planet 2‑state postal barcode image with custom XDimension and default bar height.
// Tags: planet, postal, barcode, generation, xdimension, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generation of a Planet 2‑state postal barcode with a custom XDimension.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates and saves the barcode image.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "PlanetBarcode.png");

        // Initialize the barcode generator for the Planet symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Planet, "123456"))
        {
            // Set a custom XDimension (module width) in pixels; bar height remains default.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Planet barcode saved to: {outputPath}");
    }
}