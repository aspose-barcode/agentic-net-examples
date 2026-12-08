// Title: Generate Dutch KIX Barcode and Save as PNG
// Description: Demonstrates generating a Dutch KIX barcode with Aspose.BarCode, encoding a KIX number, and saving the result as a PNG image file.
// Category-Description: This example belongs to the barcode generation category of Aspose.BarCode, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical scenarios include creating barcodes for product labeling, inventory tracking, and document automation. Developers often need to select a symbology, set the code text, and export the barcode to common image formats such as PNG or JPEG.
// Prompt: Set BarcodeGenerator.BarcodeType to EncodeTypes.DutchKIX, input KIX number, and save the barcode image to file.
// Tags: barcode, dutchkix, encode, png, aspose.barcode, generation, image, save

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Dutch KIX barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a BarcodeGenerator, configures it for Dutch KIX,
    /// sets the KIX number, and writes the barcode image to disk.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DutchKIX.png");

        // Initialize the barcode generator with the Dutch KIX symbology.
        // The second argument (code text) is left empty because it will be set later.
        using (var generator = new BarcodeGenerator(EncodeTypes.DutchKIX, ""))
        {
            // Explicitly set the symbology (redundant but clarifies intent).
            generator.BarcodeType = EncodeTypes.DutchKIX;

            // Assign the KIX number that should be encoded in the barcode.
            generator.CodeText = "123456ASPOSE";

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Dutch KIX barcode saved to: {outputPath}");
    }
}