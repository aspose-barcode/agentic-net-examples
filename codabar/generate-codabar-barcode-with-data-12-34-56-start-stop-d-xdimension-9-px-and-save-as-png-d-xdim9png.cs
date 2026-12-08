// Title: Generate Codabar barcode with custom X-dimension and start/stop symbols
// Description: Demonstrates creating a Codabar barcode with data '12/34/56', setting the start/stop symbols to D, configuring the X‑dimension to 9 px, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Codabar. It shows typical operations such as setting barcode parameters (XDimension, start/stop symbols) and exporting the image. Developers working with barcode creation, especially Codabar symbology, often need to customize visual properties and output formats using the Aspose.BarCode API.
// Prompt: Generate a Codabar barcode with data '12/34/56', start/stop D, XDimension 9 px, and save as PNG 'd_xdim9.png'.
// Tags: codabar, barcode generation, xdimension, png, aspose.barcode, encode types

using System;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Codabar barcode with specific parameters
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputPath = "d_xdim9.png";

        // Initialize the barcode generator with Codabar symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "12/34/56"))
        {
            // Set the X-dimension (module width) to 9 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 9f;

            // Configure the start and stop symbols to 'D'.
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.D;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.D;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }
    }
}