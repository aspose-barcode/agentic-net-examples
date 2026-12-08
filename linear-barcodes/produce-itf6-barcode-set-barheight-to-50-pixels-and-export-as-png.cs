// Title: Generate ITF6 barcode and save as PNG
// Description: Demonstrates creating an ITF6 barcode with a custom bar height and exporting it to a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.ITF6. Typical use cases include creating compact numeric barcodes for inventory or shipping labels, where developers need to adjust visual properties like bar height before saving the image in common formats such as PNG.
// Prompt: Produce an ITF6 barcode, set BarHeight to 50 pixels, and export as PNG.
// Tags: itf6, barcode, generation, barheight, png, aspose.barcode, image-export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an ITF6 barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a barcode, sets its height, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "ITF6.png");

        // Initialize the barcode generator with ITF6 symbology and data "123456"
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.ITF6, "123456"))
        {
            // Set the bar height to 50 pixels
            generator.Parameters.Barcode.BarHeight.Pixels = 50f;

            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"ITF6 barcode saved to: {outputPath}");
    }
}