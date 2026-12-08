// Title: Generate Codabar barcode with custom start/stop symbols and X-dimension
// Description: Demonstrates creating a Codabar barcode with data "12$34+56", using start/stop symbol B, setting X-dimension to 5 px, and saving as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure Codabar symbology parameters such as start/stop symbols and X‑dimension. It uses the BarcodeGenerator class together with EncodeTypes, CodabarSymbol, and BarCodeImageFormat to produce image files. Developers often need to customize barcode size and symbology settings for printing or embedding in documents.
// Prompt: Generate a Codabar barcode with data '12$34+56', start/stop B, XDimension 5 px, and save as PNG 'b_full.png'.
// Tags: codabar, barcode generation, xdimension, png, aspose.barcode, encode types, start stop symbols

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codabar barcode with custom start/stop symbols and X-dimension, then saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Creates the barcode and saves it.
    /// </summary>
    static void Main()
    {
        // Initialize the barcode generator with Codabar symbology and data that includes start/stop symbols.
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "B12$34+56B"))
        {
            // Set the X-dimension (module width) to 5 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Configure the start and stop symbols for Codabar to be 'B'.
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.B;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.B;

            // Save the generated barcode as a PNG image file.
            generator.Save("b_full.png", BarCodeImageFormat.Png);
        }
    }
}