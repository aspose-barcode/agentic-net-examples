// Title: Generate MaxiCode Mode 4 barcode and save as BMP
// Description: Demonstrates creating a MaxiCode Mode 4 barcode with default data using Aspose.BarCode and saving it to a BMP image file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure MaxiCode symbology, set specific mode options, and export the result in a raster image format. It showcases the BarcodeGenerator class, EncodeTypes enumeration, and BarCodeImageFormat for common use cases such as shipping labels or inventory tracking where MaxiCode is required.
// Prompt: Generate a MaxiCode Mode 4 barcode with default primary data and store the result in BMP format.
// Tags: maxicode, barcode generation, bmp output, aspnet, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a MaxiCode Mode 4 barcode and saving it as a BMP file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working directory
        string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        // Ensure the output directory exists
        Directory.CreateDirectory(outputDirectory);
        // Build the full path for the BMP file
        string outputPath = Path.Combine(outputDirectory, "MaxiCodeMode4.bmp");

        // Initialize the barcode generator for MaxiCode with sample data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.MaxiCode, "Sample MaxiCode Mode 4"))
        {
            // Set the X-dimension (module size) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 15;
            // Configure the MaxiCode mode to Mode 4
            generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode4;
            // Save the generated barcode as a BMP image
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"MaxiCode Mode 4 barcode saved to: {outputPath}");
    }
}