// Title: Generate a Codabar barcode and save as PNG
// Description: Demonstrates creating a Codabar barcode using Aspose.BarCode, setting the code text, and saving the image to a file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class to encode data in the Codabar symbology. Typical use cases include generating barcodes for library systems, blood banks, and other applications that require Codabar. Developers often need to set the barcode type, assign the code text, and export the result to common image formats such as PNG.
// Prompt: Set BarcodeGenerator.BarcodeType to EncodeTypes.Codabar, assign sample text, and save the barcode image.
// Tags: codabar, barcode generation, image output, aspose.barcode, png, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codabar barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures it, and writes the image file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "codabar.png");

        // Initialize the barcode generator with Codabar type; the initial code text is empty.
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, ""))
        {
            // Explicitly set the barcode symbology to Codabar (redundant but clarifies intent).
            generator.BarcodeType = EncodeTypes.Codabar;

            // Assign the sample text to be encoded in the barcode.
            generator.CodeText = "123456";

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}