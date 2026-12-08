// Title: Generate DataBar Omnidirectional barcode and save as PNG
// Description: This example creates a DataBar Omnidirectional barcode with a specified bar height and saves it as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode generation features, focusing on the BarcodeGenerator class to produce linear and stacked symbologies. Typical use cases include encoding product identifiers for retail scanning and creating printable barcode assets. Developers often need to adjust dimensions, format, and output options, which this example illustrates.
// Prompt: Generate DataBar Omnidirectional barcode using EncodeTypes.DatabarOmniDirectional, set BarHeight 30 pixels, save PNG.
// Tags: databar, omnidirectional, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DataBar Omnidirectional barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures dimensions, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DatabarOmniDirectional.png");

        // Initialize the barcode generator with the DataBar Omnidirectional symbology and sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DatabarOmniDirectional, "(01)12345678901231"))
        {
            // Set the X-dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Set the bar height to 30 pixels as required.
            generator.Parameters.Barcode.BarHeight.Pixels = 30f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}