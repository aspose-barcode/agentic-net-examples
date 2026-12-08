// Title: Generate Code39 barcode and save as JPEG
// Description: Demonstrates creating a Code39 barcode with the data "CODE39TEST" and saving it as a JPEG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Code39 to produce barcodes. Typical use cases include generating product labels, inventory tags, or shipping codes where Code39 symbology is required. Developers often need to create barcodes programmatically and export them to common image formats such as JPEG for integration into documents or web pages.
// Prompt: Create a Code39 barcode with data "CODE39TEST" and save as JPEG.
// Tags: code39, barcode generation, jpeg output, aspose.barcode, encode types, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code39 barcode and saving it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output JPEG file
        string outputFile = Path.Combine(Environment.CurrentDirectory, "Code39Test.jpg");

        // Initialize the barcode generator with Code39 symbology and the desired data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "CODE39TEST"))
        {
            // Save the generated barcode image as a JPEG file
            generator.Save(outputFile, BarCodeImageFormat.Jpeg);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to: {outputFile}");
    }
}