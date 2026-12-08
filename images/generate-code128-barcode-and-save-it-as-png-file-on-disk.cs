// Title: Generate Code128 barcode and save as PNG
// Description: Demonstrates creating a Code128 barcode using Aspose.BarCode and writing it to a PNG file on disk.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes to produce barcodes. Typical use cases include creating product labels, shipping tags, or inventory codes. Developers often need to generate barcodes programmatically and save them in common image formats such as PNG, JPEG, or BMP.
// Prompt: Generate a Code128 barcode and save it as a PNG file on disk.
// Tags: code128, barcode generation, png output, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a BarcodeGenerator for Code128, saves the image, and writes the output path to console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "code128.png");

        // Initialize the barcode generator with Code128 symbology and the data to encode
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}