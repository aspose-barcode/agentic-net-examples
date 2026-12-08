// Title: Generate Code128 barcode with custom X-dimension and PNG output
// Description: This sample demonstrates how to create a Code128 barcode, adjust its X-dimension to 0.3 inches, and save the result as a PNG image using the default resolution.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of the BarcodeGenerator class together with EncodeTypes and BarCodeImageFormat to produce barcodes. Typical scenarios include creating product labels, shipping tags, or inventory codes where precise module sizing is required. Developers often need to customize dimensions, symbology, and output formats, making this pattern a common reference for barcode creation tasks.
// Prompt: Generate a barcode using XDimension.Inches 0.3, default resolution, and output PNG file.
// Tags: code128, barcode generation, xdimension, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with a custom X-dimension and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures dimensions, saves the image, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the X-dimension (module width) to 0.3 inches.
            generator.Parameters.Barcode.XDimension.Inches = 0.3f;

            // Save the generated barcode image as a PNG file using the default resolution.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}