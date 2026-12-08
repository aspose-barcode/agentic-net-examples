// Title: Generate DataBar Limited barcode and save as PNG
// Description: Demonstrates how to create a DataBar Limited barcode using Aspose.BarCode, configure its dimensions, and save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical use cases include creating product barcodes for retail, inventory, and logistics applications where DataBar Limited symbology is required. Developers often need to adjust visual parameters such as XDimension and BarHeight to meet printing specifications.
// Prompt: Generate DataBar Limited barcode using EncodeTypes.DatabarLimited, set XDimension 7 pixels and BarHeight 50 pixels, save PNG.
// Tags: databar limited, barcode generation, png output, aspose.barcode, xdimension, barheight

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DataBar Limited barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures its size, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "databar_limited.png");

        // Initialize the barcode generator with the DataBar Limited symbology and sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.DatabarLimited, "(01)12345678901231"))
        {
            // Set the X-dimension (module width) to 7 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 7f;

            // Set the barcode bar height to 50 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 50f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"DataBar Limited barcode saved to: {outputPath}");
    }
}