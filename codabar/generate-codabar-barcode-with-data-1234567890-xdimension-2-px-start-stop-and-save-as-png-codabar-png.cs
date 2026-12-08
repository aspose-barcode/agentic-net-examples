// Title: Generate Codabar barcode with start/stop A and save as PNG
// Description: Demonstrates creating a Codabar barcode with data "1234567890", setting X-dimension to 2 px, using start/stop symbol A, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as symbology, X‑dimension, and start/stop symbols using the BarcodeGenerator class. Typical use cases include generating machine‑readable labels for inventory, shipping, or point‑of‑sale systems. Developers often need to customize barcode appearance and export formats, and this snippet shows the essential API calls for those tasks.
// Prompt: Generate a Codabar barcode with data '1234567890', XDimension 2 px, start/stop A, and save as PNG 'codabar_A.png'.
// Tags: codabar, barcode generation, png, xdimension, startstop, aspose.barcode, csharp

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codabar barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a BarcodeGenerator, configures parameters, and saves the image.
    /// </summary>
    static void Main()
    {
        // Output file name for the generated barcode image
        const string outputFile = "codabar_A.png";

        // Initialize the generator with Codabar symbology and the desired data string
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "1234567890"))
        {
            // Set the X-dimension (module width) to 2 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Configure start and stop symbols to 'A' for Codabar
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.A;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.A;

            // Save the generated barcode as a PNG image
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }
    }
}