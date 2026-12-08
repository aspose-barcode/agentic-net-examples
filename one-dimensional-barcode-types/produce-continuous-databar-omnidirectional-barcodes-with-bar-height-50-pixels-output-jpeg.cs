// Title: Generate DataBar Omnidirectional Barcode as JPEG
// Description: Creates a DataBar Omnidirectional barcode with a bar height of 50 pixels and saves it as a JPEG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to produce continuous linear barcodes using the BarcodeGenerator class. It covers setting barcode dimensions, selecting the DatabarOmniDirectional symbology, and exporting the result to a JPEG file—common tasks for developers integrating barcode creation into .NET applications.
// Prompt: Produce continuous DataBar Omnidirectional barcodes with bar height 50 pixels, output JPEG.
// Tags: databar, omnidirectional, barcode, generation, jpeg, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a DataBar Omnidirectional barcode and saving it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, configures the barcode generator,
    /// and saves the generated barcode image.
    /// </summary>
    static void Main()
    {
        // Determine output folder path and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting JPEG file
        string outputPath = Path.Combine(outputDir, "DataBarOmniDirectional.jpg");

        // Initialize the generator with DatabarOmniDirectional symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.DatabarOmniDirectional, "(01)12345678901231"))
        {
            // Set the X-dimension (module width) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Set the bar height to 50 pixels as required
            generator.Parameters.Barcode.BarHeight.Pixels = 50f;

            // Save the barcode image as JPEG
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}