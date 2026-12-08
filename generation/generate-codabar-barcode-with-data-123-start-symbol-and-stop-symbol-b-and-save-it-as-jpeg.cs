// Title: Generate Codabar barcode with start/stop symbols and save as JPEG
// Description: Demonstrates creating a Codabar barcode with data "123", using start symbol A and stop symbol B, and saving the image as a JPEG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure Codabar-specific parameters such as start and stop symbols using the BarcodeGenerator class. Typical use cases include generating printable barcodes for inventory, shipping, or point‑of‑sale systems where Codabar is required. Developers often need to set symbology options and export the result to common image formats like JPEG.
// Prompt: Generate a Codabar barcode with data "123", start symbol A and stop symbol B, and save it as JPEG.
// Tags: codabar, barcode generation, jpeg, aspose.barcode, encode types, start symbol, stop symbol

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codabar barcode with specific start/stop symbols and saving it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures symbols, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Codabar_A_B_123.jpg");

        // Initialize the barcode generator with Codabar symbology and data "123"
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Codabar, "123"))
        {
            // Set the start symbol to 'A'
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.A;
            // Set the stop symbol to 'B'
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.B;

            // Save the generated barcode as a JPEG image
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}