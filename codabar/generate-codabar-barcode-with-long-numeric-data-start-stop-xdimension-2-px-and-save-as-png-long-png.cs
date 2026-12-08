// Title: Generate Codabar barcode with long numeric data and custom X-dimension
// Description: Creates a Codabar barcode containing a long numeric string, sets start/stop symbols to A, configures X-dimension to 2 px, and saves the result as a PNG file.
// Category-Description: This example demonstrates how to use Aspose.BarCode to generate barcodes. It focuses on the BarcodeGenerator class with EncodeTypes.Codabar, configuring barcode parameters such as XDimension and start/stop symbols, and saving the output in PNG format. Typical use cases include creating printable barcodes for inventory, shipping, or point‑of‑sale systems where developers need fine‑grained control over barcode appearance.
// Prompt: Generate a Codabar barcode with long numeric data, start/stop A, XDimension 2 px, and save as PNG 'long_a.png'.
// Tags: codabar, barcode, generation, png, xdimension, aspose.barcode, encode-types

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codabar barcode with a long numeric string,
/// custom start/stop symbols, and a specific X-dimension, then saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "long_a.png";

        // Define a long numeric string to encode.
        string data = "12345678901234567890123456789012345678901234567890";

        // Initialize the barcode generator with Codabar symbology and the data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, data))
        {
            // Set the X-dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure start and stop symbols to 'A'.
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.A;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.A;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}