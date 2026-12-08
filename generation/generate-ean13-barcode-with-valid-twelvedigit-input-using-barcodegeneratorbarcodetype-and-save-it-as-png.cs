// Title: Generate and Save an EAN13 Barcode as PNG
// Description: Demonstrates creating a valid 12‑digit EAN13 barcode using Aspose.BarCode's BarcodeGenerator and saving it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes to produce common symbologies. Typical use cases include generating product barcodes for retail, inventory, or packaging systems. Developers often need to configure barcode dimensions and export formats, which this snippet shows.
// Prompt: Generate an EAN13 barcode with valid twelve-digit input using BarcodeGenerator.BarcodeType and save it as PNG.
// Tags: ean13, barcode generation, png, aspose.barcode, encode types, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating an EAN13 barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its size, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ean13.png");

        // Initialize the generator with EAN13 symbology and a valid 12‑digit data string
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.EAN13, "123456789012"))
        {
            // Set the X‑dimension (module width) to 2 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"EAN13 barcode saved to: {outputPath}");
    }
}