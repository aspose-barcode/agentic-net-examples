// Title: Generate Code128 Barcode with Custom XDimension and Export to PNG
// Description: Demonstrates creating a Code128 barcode, setting the XDimension to 4 pixels, disabling auto-size, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes, configure barcode parameters such as AutoSizeMode and XDimension, and export the barcode using BarCodeImageFormat. Typical use cases include generating barcodes for product labeling, inventory tracking, and point‑of‑sale systems. Developers often need to control visual dimensions and output formats to meet printing and display requirements.
// Prompt: Create barcode with XDimension 4 pixels, AutoSizeMode None, and export PNG image.
// Tags: code128, xdimension, autosizemode, png, aspose.barcode, barcode generation, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with a specific XDimension,
/// disables automatic sizing, and saves the barcode as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Create a BarcodeGenerator for Code128 symbology with the data "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Disable automatic sizing so that the barcode dimensions are controlled manually.
            generator.Parameters.AutoSizeMode = AutoSizeMode.None;

            // Set the XDimension (module width) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode image as a PNG file to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}