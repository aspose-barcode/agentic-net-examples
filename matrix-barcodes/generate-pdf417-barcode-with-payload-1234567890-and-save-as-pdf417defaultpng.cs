// Title: Generate PDF417 barcode and save as PNG
// Description: Demonstrates creating a PDF417 barcode with a simple numeric payload and saving it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Pdf417. Typical use cases include encoding data for shipping labels, inventory tracking, or document security. Developers often need to generate barcodes programmatically and export them to common image formats such as PNG, JPEG, or BMP.
// Prompt: Generate a PDF417 barcode with payload "1234567890" and save as Pdf417Default.png.
// Tags: pdf417, barcode generation, png, aspose.barcode, encode types, image export

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a PDF417 barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a BarcodeGenerator for PDF417, encodes the payload, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define the output file name
        string outputPath = "Pdf417Default.png";

        // Initialize the barcode generator with PDF417 symbology and the data to encode
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "1234567890"))
        {
            // Save the generated barcode image in PNG format
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }
    }
}