// Title: Generate GS1 DataMatrix barcode with custom X-dimension
// Description: Demonstrates creating a GS1 DataMatrix barcode, setting the X-dimension in pixels, and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.GS1DataMatrix. It shows configuring barcode parameters such as XDimension and exporting the result to common image formats. Developers working with GS1 DataMatrix symbology for product identification or inventory systems often need to customize size and save the image for integration into applications.
// Prompt: Generate a GS1 DataMatrix barcode with XDimension.Pixels 2 and CodeText "(01)22222222222226" then save PNG.
// Tags: gs1datamatrix, barcode, generation, xdimension, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 DataMatrix barcode with a specific X-dimension and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its X-dimension, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1datamatrix.png");

        // Initialize the barcode generator with GS1 DataMatrix symbology and the required code text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, "(01)22222222222226"))
        {
            // Set the X-dimension (module size) to 2 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"GS1 DataMatrix barcode saved to: {outputPath}");
    }
}