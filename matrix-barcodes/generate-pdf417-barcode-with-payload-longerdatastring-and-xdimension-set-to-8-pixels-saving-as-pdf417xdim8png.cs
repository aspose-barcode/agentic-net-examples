// Title: Generate PDF417 barcode with custom XDimension
// Description: Demonstrates creating a PDF417 barcode with a longer data string and setting the X-dimension to 8 pixels, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension using the BarcodeGenerator class. Typical use cases include customizing barcode size for printing or scanning requirements. Developers often need to adjust dimensions, symbology, and output formats when integrating barcode creation into .NET applications.
// Prompt: Generate a PDF417 barcode with payload "LongerDataString" and XDimension set to 8 pixels, saving as Pdf417XDim8.png.
// Tags: pdf417, barcode generation, png, xdimension, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Entry point for the PDF417 barcode generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a PDF417 barcode with a custom X-dimension and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "Pdf417XDim8.png";

        // Initialize the barcode generator with PDF417 symbology and the desired data payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "LongerDataString"))
        {
            // Set the X-dimension (module width) to 8 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 8f;

            // Save the generated barcode image in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the full path of the saved barcode image.
        Console.WriteLine($"Barcode saved to {Path.GetFullPath(outputPath)}");
    }
}