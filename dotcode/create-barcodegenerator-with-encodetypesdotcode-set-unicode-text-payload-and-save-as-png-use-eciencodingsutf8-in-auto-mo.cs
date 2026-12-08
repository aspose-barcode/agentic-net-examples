// Title: Generate DotCode barcode with Unicode payload and save as PNG
// Description: Demonstrates creating a DotCode barcode containing the Russian word 'Привет', configuring automatic encoding mode and UTF‑8 ECI, then saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DotCode. It shows typical steps such as setting barcode parameters (EncodeMode, ECIEncoding) and saving the result. Developers working on product labeling, inventory tracking, or any scenario requiring DotCode symbology can use this pattern to embed Unicode data in barcodes.
// Prompt: Create a BarcodeGenerator with EncodeTypes.DotCode, set Unicode text payload 'Привет', and save as PNG. Use ECIEncodings.UTF8 in Auto mode.
// Tags: dotcode, barcode, generation, unicode, utf8, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DotCode barcode with a Unicode payload and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCode_Privet.png");

        // Create a BarcodeGenerator for DotCode symbology with the Unicode text "Привет".
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "Привет"))
        {
            // Set the DotCode encoding mode to Auto, allowing the library to choose the optimal mode.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Auto;

            // Specify UTF‑8 as the ECI (Extended Channel Interpretation) encoding.
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated barcode image as a PNG file to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}