// Title: Generate Codabar barcode with custom X-dimension
// Description: Demonstrates creating a Codabar barcode with data "123456", setting start/stop symbols to 'C', configuring X-dimension to 4 pixels, and saving as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as symbology, start/stop symbols, and X-dimension using the BarcodeGenerator class. Typical use cases include generating machine-readable labels for inventory, shipping, or point‑of‑sale systems where Codabar is required. Developers often need to customize size and appearance before exporting to common image formats.
// Prompt: Generate a Codabar barcode with data '123456', start/stop C, XDimension 4 px, and save as PNG 'c_xdim4.png'.
// Tags: codabar, barcode generation, xdimension, png, aspose.barcode, aspose.drawing

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Codabar barcode with specific parameters and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a BarcodeGenerator, configures X-dimension and start/stop symbols, and saves the image.
    /// </summary>
    static void Main()
    {
        // Initialize generator with Codabar symbology and data string
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "123456"))
        {
            // Set the X-dimension (module width) to 4 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Define start and stop symbols as 'C' for Codabar
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.C;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.C;

            // Save the generated barcode as a PNG file
            generator.Save("c_xdim4.png", BarCodeImageFormat.Png);
        }
    }
}