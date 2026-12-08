// Title: Generate Code16K barcode with custom quiet zone and save as PNG
// Description: Demonstrates creating a Code16K barcode, adjusting the right quiet zone coefficient, and exporting the result to a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as X‑Dimension and quiet zone settings using the BarcodeGenerator class. Typical use cases include generating high‑density linear barcodes for inventory, shipping, or document tracking where precise layout control is required. Developers often need to customize quiet zones, dimensions, and output formats when integrating barcode creation into automated workflows.
// Prompt: Generate a Code16K barcode, set QuietZoneRightCoef to 20, and write the image to a PNG file.
// Tags: code16k, barcode, generation, quietzone, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code16K barcode with a custom right quiet zone and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code16K.png");

        // Initialize the barcode generator with Code16K symbology and the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, "Aspose.Barcode"))
        {
            // Set the X‑dimension (module width) to 2 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Adjust the right quiet zone coefficient to 20 (increases right margin)
            generator.Parameters.Barcode.Code16K.QuietZoneRightCoef = 20;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}