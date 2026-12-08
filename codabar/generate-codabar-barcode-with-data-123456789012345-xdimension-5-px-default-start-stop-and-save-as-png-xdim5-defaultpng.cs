// Title: Generate Codabar barcode with custom XDimension
// Description: Demonstrates creating a Codabar barcode with data "123456789012345", setting the XDimension to 5 px, and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as XDimension using the BarcodeGenerator class. Typical use cases include producing printable barcodes with specific module sizes for scanners. Developers often need to adjust dimensions, symbology, and output formats when integrating barcode creation into .NET applications.
// Prompt: Generate a Codabar barcode with data '123456789012345', XDimension 5 px, default start/stop, and save as PNG 'xdim5_default.png'.
// Tags: codabar, barcode generation, xdimension, png, aspose.barcode, .net

using System;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Codabar barcode with a custom XDimension and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures its XDimension, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define output file name
        const string outputFile = "xdim5_default.png";

        // Initialize the barcode generator with Codabar symbology and the desired data
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "123456789012345"))
        {
            // Set the XDimension (module width) to 5 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Save the generated barcode as a PNG image
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputFile}");
    }
}