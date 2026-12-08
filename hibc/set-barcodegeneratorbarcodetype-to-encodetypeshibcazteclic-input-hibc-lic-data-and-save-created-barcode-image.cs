// Title: Generate HIBC Aztec LIC Barcode and Save as PNG
// Description: Demonstrates creating a HIBC Aztec LIC barcode using Aspose.BarCode, setting dimensions, and saving the image to a file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.HIBCAztecLIC to produce HIBC LIC barcodes. Typical use cases include labeling medical or pharmaceutical products where HIBC standards are required. Developers often need to configure barcode parameters such as X-dimension and export the result to common image formats.
// Prompt: Set BarcodeGenerator.BarcodeType to EncodeTypes.HIBCAztecLIC, input HIBC LIC data, and save the created barcode image.
// Tags: hibc, aztec, lic, barcode, generation, png, aspnet, barcodgenerator, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a HIBC Aztec LIC barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its size, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "HIBCAztecLIC.png");

        // Initialize the barcode generator with HIBCAztecLIC type and the required data.
        using (var generator = new BarcodeGenerator(EncodeTypes.HIBCAztecLIC, "A99912345"))
        {
            // Set the X-dimension (module width) of the barcode in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 5;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}