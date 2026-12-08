// Title: Generate Aztec Rune barcode and save as PNG
// Description: Demonstrates creating an Aztec barcode in Rune SymbolMode with a numeric payload and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure Aztec barcode parameters such as SymbolMode. It shows usage of the BarcodeGenerator class, EncodeTypes enumeration, and saving the barcode with BarCodeImageFormat. Developers often need to generate Aztec barcodes for compact data encoding in mobile or security applications, and this snippet provides a quick reference.
// Prompt: Generate Aztec barcode Rune SymbolMode with numeric payload 123 and store PNG image.
// Tags: aztec, rune, symbolmode, barcode generation, png, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an Aztec barcode in Rune SymbolMode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AztecRune.png");

        // Initialize the barcode generator with Aztec symbology and the numeric payload "123".
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "123"))
        {
            // Configure the Aztec barcode to use Rune SymbolMode.
            generator.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.Rune;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Aztec Rune barcode saved to: {outputPath}");
    }
}