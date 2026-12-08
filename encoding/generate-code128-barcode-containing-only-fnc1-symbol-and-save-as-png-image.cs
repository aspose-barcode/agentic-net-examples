// Title: Generate Code128 barcode with FNC1 only and save as PNG
// Description: Demonstrates how to create a Code128 barcode that contains only the FNC1 function character using Aspose.BarCode and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.Code128, setting barcode parameters, and exporting to common image formats. Developers working with barcode creation for GS1-128 (Code128) often need to embed FNC1 symbols for application identifiers; this snippet shows the minimal setup required.
// Prompt: Generate a Code128 barcode containing only FNC1 symbol and save as PNG image.
// Tags: code128, fnc1, barcode generation, png, aspose.barcode, barcodegenerator, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode containing only the FNC1 character
/// and saves it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its dimensions,
    /// saves it to a file, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the FNC1 character (ASCII value 200) required for GS1-128 barcodes.
        const char FNC1 = (char)200;

        // Build the full output file path in the current working directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "Code128FNC1.png");

        // Initialize the barcode generator with Code128 symbology and the FNC1 character as data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, FNC1.ToString()))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine("Barcode saved to: " + outputPath);
    }
}