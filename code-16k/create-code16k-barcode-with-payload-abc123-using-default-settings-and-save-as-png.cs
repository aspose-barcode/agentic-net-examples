// Title: Generate Code16K Barcode and Save as PNG
// Description: Demonstrates creating a Code16K barcode with the payload "ABC123" using Aspose.BarCode default settings and saving it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes to produce barcodes. Typical use cases include generating product labels, inventory tags, or any application requiring Code16K symbology. Developers often need to create barcodes programmatically and export them to common image formats such as PNG.
// Prompt: Create a Code16K barcode with payload "ABC123" using default settings and save as PNG.
// Tags: code16k, barcode, generation, png, aspose.barcode, encode, image

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code16K barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "Code16K.png");

        // Create a BarcodeGenerator with Code16K symbology and the specified payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code16K, "ABC123"))
        {
            // Save the generated barcode image to the defined path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}