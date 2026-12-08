// Title: Generate DataBar Stacked Omnidirectional barcode and save as PNG
// Description: Demonstrates creating a DataBar Stacked Omnidirectional barcode using Aspose.BarCode, setting XDimension to 2 pixels and AspectRatio to 20, then saving the image as PNG.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure DataBar symbologies with specific dimensions and aspect ratios. It uses the BarcodeGenerator class together with EncodeTypes and BarCodeImageFormat to produce raster images. Developers often need to customize barcode size parameters for printing or scanning requirements, and this snippet shows the typical steps for such customizations.
// Prompt: Generate DataBar Stacked Omnidirectional barcode using EncodeTypes.DatabarStackedOmniDirectional, set XDimension 2 pixels and AspectRatio 20, save PNG.
// Tags: databar, stacked omnidirectional, barcode generation, png, aspose.barcode, xdimension, aspectratio

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a DataBar Stacked Omnidirectional barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates and saves the barcode.
    /// </summary>
    static void Main(string[] args)
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DatabarStackedOmniDirectional.png");

        // Initialize the barcode generator with the desired symbology and data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DatabarStackedOmniDirectional, "(01)12345678901231"))
        {
            // Set the X-dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Set the DataBar aspect ratio to 20.
            generator.Parameters.Barcode.DataBar.AspectRatio = 20f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}