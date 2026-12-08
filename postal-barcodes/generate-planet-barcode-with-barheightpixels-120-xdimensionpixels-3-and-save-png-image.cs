// Title: Generate Planet Barcode and Save as PNG
// Description: Creates a Planet barcode with specific dimensions and saves it as a PNG image file.
// Category-Description: This example demonstrates the Aspose.BarCode generation API, focusing on the BarcodeGenerator class with EncodeTypes.Planet. It shows how to configure barcode parameters such as XDimension and BarHeight, then export the result to a PNG image. Developers working with barcode creation, custom sizing, and image output will find this pattern useful for integrating barcode generation into .NET applications.
// Prompt: Generate a Planet barcode with BarHeight.Pixels 120, XDimension.Pixels 3, and save PNG image.
// Tags: planet, barcode, generation, png, aspose.barcode, xdimension, barheight

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a Planet barcode with custom dimensions and save it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Configures barcode parameters and writes the image to disk.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "PlanetBarcode.png");

        // Initialize the barcode generator for the Planet symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Planet, "123456"))
        {
            // Set the X‑dimension (module width) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Set the bar height to 120 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 120f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Planet barcode saved to: {outputPath}");
    }
}