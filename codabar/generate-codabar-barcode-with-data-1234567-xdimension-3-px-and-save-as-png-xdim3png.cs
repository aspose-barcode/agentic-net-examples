// Title: Generate Codabar barcode with custom XDimension and save as PNG
// Description: Demonstrates creating a Codabar barcode with data '123-45-67', setting the X‑dimension to 3 px, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Codabar. Typical use cases include generating machine‑readable barcodes for inventory, shipping, or point‑of‑sale systems. Developers often need to customize visual parameters such as XDimension and export the result to common image formats like PNG.
// Prompt: Generate a Codabar barcode with data '123-45-67', XDimension 3 px, and save as PNG 'xdim3.png'.
// Tags: codabar, barcode generation, xdimension, png, aspose.barcode, csharp

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Codabar barcode, configures its X‑dimension,
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputFile = "xdim3.png";

        // Initialize the barcode generator with Codabar symbology and the desired data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Codabar, "123-45-67"))
        {
            // Set the X‑dimension (module width) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user that the barcode has been saved.
        Console.WriteLine($"Codabar barcode saved to '{outputFile}'.");
    }
}