// Title: Generate a UPC-A barcode and save as GIF
// Description: Demonstrates creating a UPC-A barcode with 11-digit data and saving it as a GIF image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.UPCA. Typical use cases include creating product barcodes for retail, inventory, or packaging systems. Developers often need to generate barcodes programmatically and export them to common image formats such as GIF, PNG, or JPEG.
// Prompt: Create a UPC-A barcode with 11-digit data "01234567890" and save as GIF.
// Tags: upc-a, barcode generation, gif, aspose.barcode, encode types, image export

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a UPC-A barcode and saving it as a GIF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main(string[] args)
    {
        // Define the output file name
        string outputPath = "upca.gif";

        // Initialize the barcode generator with UPC-A symbology and the data string
        using (var generator = new BarcodeGenerator(EncodeTypes.UPCA, "01234567890"))
        {
            // Save the generated barcode image as a GIF file
            generator.Save(outputPath, BarCodeImageFormat.Gif);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}