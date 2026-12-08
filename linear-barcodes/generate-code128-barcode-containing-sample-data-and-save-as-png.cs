// Title: Generate Code128 barcode and save as PNG
// Description: This example creates a Code128 barcode with sample data and writes it to a PNG file.
// Category-Description: Demonstrates basic usage of Aspose.BarCode for barcode generation. It shows how to instantiate a BarcodeGenerator with a specific EncodeTypes value, provide the data to encode, and save the resulting image using BarCodeImageFormat. Developers commonly use these APIs to embed machine‑readable codes in documents, labels, or web applications.
// Prompt: Generate a Code128 barcode containing sample data and save as PNG.
// Tags: code128, barcode generation, png, aspose.barcode, encode types, image output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Sample program that generates a Code128 barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code128Sample.png");

        // Create a BarcodeGenerator for Code128 symbology with sample data "12345678".
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}