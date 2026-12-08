// Title: Generate a Postnet barcode and export as PNG with custom dimensions
// Description: Demonstrates how to create a Postnet barcode, adjust its X‑dimension and bar height, and save the result as a PNG image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode visual properties with the BarcodeGenerator class. Developers commonly use these APIs to produce printable barcodes (e.g., Postnet for mail sorting) with precise sizing for integration into documents or labels. Typical use cases include setting XDimension, BarHeight, and exporting to common image formats such as PNG.
// Prompt: Create a Postnet barcode, set XDimension.Pixels 3, BarHeight.Pixels 95, and export PNG image.
// Tags: postnet, barcode, generation, png, xdimension, barheight, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Postnet barcode, customizes its dimensions,
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system's temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "PostnetBarcode.png");

        // Create a BarcodeGenerator for the Postnet symbology with the data "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.Postnet, "123456"))
        {
            // Set the X-dimension (module width) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3;

            // Set the bar height to 95 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 95;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Postnet barcode saved to: {outputPath}");
    }
}