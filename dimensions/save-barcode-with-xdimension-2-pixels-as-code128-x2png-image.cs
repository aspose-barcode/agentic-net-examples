// Title: Generate Code128 barcode with custom XDimension and save as PNG
// Description: Demonstrates creating a Code128 barcode, setting its X-dimension to 2 pixels, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes and BarCodeImageFormat to produce barcodes for labeling, inventory, and packaging. Developers commonly need to customize barcode dimensions, symbology, and output formats, and this snippet illustrates those typical operations.
// Prompt: Save the barcode with XDimension 2 pixels as "code128_x2.png" image.
// Tags: code128, xdimension, png, barcode generation, aspose.barcode, generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode, configures its X-dimension,
/// and saves it as a PNG image file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file name and the barcode text.
        const string outputPath = "code128_x2.png";
        const string codeText = "123456";

        // Create a BarcodeGenerator for Code128 symbology with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Set the X-dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user that the barcode has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}