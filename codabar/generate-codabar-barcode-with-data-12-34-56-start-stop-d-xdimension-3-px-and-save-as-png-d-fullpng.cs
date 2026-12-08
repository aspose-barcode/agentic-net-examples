// Title: Generate Codabar barcode with custom start/stop and X-dimension
// Description: Demonstrates creating a Codabar barcode with data "12:34:56", setting start/stop symbols to D, configuring X‑dimension to 3 px, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure Codabar symbology parameters such as start/stop symbols and X‑dimension. It uses the BarcodeGenerator class together with EncodeTypes, CodabarSymbol, and BarCodeImageFormat. Developers often need to customize barcode size and symbology settings for printing or labeling applications.
// Prompt: Generate a Codabar barcode with data '12:34:56', start/stop D, XDimension 3 px, and save as PNG 'd_full.png'.
// Tags: codabar, barcode generation, xdimension, png, aspose.barcode, encode types, startstop symbols

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codabar barcode with custom start/stop symbols and X-dimension, then saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode and writes it to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputPath = "d_full.png";

        // Initialize the barcode generator with Codabar symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "12:34:56"))
        {
            // Set the X-dimension (module width) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Configure the start and stop symbols to 'D'.
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.D;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.D;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }
    }
}