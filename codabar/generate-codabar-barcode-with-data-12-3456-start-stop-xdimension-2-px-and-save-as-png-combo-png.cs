// Title: Generate Codabar barcode with start/stop symbols and custom X-dimension
// Description: Demonstrates creating a Codabar barcode containing the data "12$34.56", setting start/stop symbols to A, adjusting the X‑dimension to 2 px, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure Codabar symbology using the BarcodeGenerator class. It shows setting barcode parameters such as XDimension and start/stop symbols, then exporting the image with BarCodeImageFormat. Developers working with barcode creation for labeling, inventory, or point‑of‑sale systems often need these settings to meet specification requirements.
// Prompt: Generate a Codabar barcode with data '12$34.56', start/stop A, XDimension 2 px, and save as PNG 'combo_A.png'.
// Tags: codabar, barcode generation, xdimension, png, aspose.barcode, encode types, startstop symbols

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codabar barcode with custom parameters and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures parameters, saves the image, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputFile = "combo_A.png";

        // Initialize the barcode generator with Codabar symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "12$34.56"))
        {
            // Set the X-dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure the start and stop symbols to 'A'.
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.A;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.A;

            // Save the generated barcode as a PNG image.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputFile}");
    }
}