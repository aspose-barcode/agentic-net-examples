// Title: Generate DataBar Truncated barcode and save as PNG
// Description: Demonstrates creating a DataBar Truncated barcode using Aspose.BarCode, configuring dimensions, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DatabarTruncated. Typical use cases include encoding GS1 data for retail, setting XDimension and BarHeight for precise sizing, and exporting the result to common image formats. Developers often need quick code snippets for barcode creation, customization, and file output in .NET applications.
// Prompt: Generate DataBar Truncated barcode using EncodeTypes.DatabarTruncated, set XDimension 3 pixels and BarHeight 35 pixels, save PNG.
// Tags: databar truncated barcode generation png aspnet asp.net core aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DataBar Truncated barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a BarcodeGenerator, configures dimensions, and saves the barcode.
    /// </summary>
    static void Main(string[] args)
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DatabarTruncated.png");

        // Initialize the barcode generator with DataBar Truncated symbology and sample GS1 data
        using (var generator = new BarcodeGenerator(EncodeTypes.DatabarTruncated, "(01)12345678901231"))
        {
            // Set the X-dimension (module width) to 3 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 3f;
            // Set the bar height to 35 pixels
            generator.Parameters.Barcode.BarHeight.Pixels = 35f;

            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}