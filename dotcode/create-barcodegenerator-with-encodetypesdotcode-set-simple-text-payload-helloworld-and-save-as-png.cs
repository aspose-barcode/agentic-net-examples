// Title: Generate DotCode barcode and save as PNG
// Description: Demonstrates creating a DotCode barcode with a simple text payload and saving it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes to produce barcodes. Typical use cases include creating machine-readable symbols for product labeling, inventory tracking, or marketing materials. Developers often need to generate barcodes programmatically and export them to common image formats such as PNG, JPEG, or BMP.
// Prompt: Create a BarcodeGenerator with EncodeTypes.DotCode, set simple text payload 'HelloWorld', and save as PNG.
// Tags: dotcode, barcode, generation, png, aspose.barcode, encode, image

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DotCode barcode with the text "HelloWorld"
/// and saves it as a PNG image file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command-line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "HelloWorld_DotCode.png");

        // Create a BarcodeGenerator for DotCode symbology with the payload "HelloWorld".
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "HelloWorld"))
        {
            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}