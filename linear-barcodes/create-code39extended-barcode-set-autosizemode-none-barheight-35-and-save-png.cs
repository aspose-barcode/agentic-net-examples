// Title: Generate Code39Extended Barcode and Save as PNG
// Description: Demonstrates creating a Code39Extended (Full ASCII) barcode, disabling auto-size, setting a custom bar height, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It shows how to use the BarcodeGenerator class with EncodeTypes.Code39FullASCII, configure Parameters such as AutoSizeMode and BarHeight, and export the result with BarCodeImageFormat. Developers often need to generate barcodes with precise dimensions for printing or embedding in documents, and this snippet illustrates the typical steps.
// Prompt: Create a Code39Extended barcode, set AutoSizeMode None, BarHeight 35, and save PNG.
// Tags: code39, barcode, generation, autosizemode, barheight, png, aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code39Extended barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "Code39Extended.png";

        // Create a BarcodeGenerator for Code39FullASCII (Code39Extended) with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, "Sample123"))
        {
            // Disable automatic sizing to allow manual dimension control.
            generator.Parameters.AutoSizeMode = AutoSizeMode.None;

            // Set the barcode bar height to 35 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 35f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}