// Title: Generate Codablock‑F barcode with multiline data and save as BMP
// Description: Demonstrates creating a Codablock‑F barcode containing multiple lines of text and exporting it to a BMP image file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.CodablockF. It shows setting visual parameters such as X‑dimension and aspect ratio, handling multiline input, and saving the result in BMP format—common tasks for developers needing high‑density 2‑D barcodes in desktop or web applications.
// Prompt: Generate a Codablock‑F barcode with multiline data and export the image as a BMP file.
// Tags: codablock-f, barcode generation, multiline data, bmp output, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a Codablock‑F barcode with multiline text and saves it as a BMP image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output BMP file in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CodablockF_Multiline.bmp");

        // Define the barcode data containing multiple lines separated by newline characters
        string codeText = "First line\nSecond line\nThird line";

        // Create a BarcodeGenerator for Codablock‑F using the multiline text
        using (var generator = new BarcodeGenerator(EncodeTypes.CodablockF, codeText))
        {
            // Optional visual settings: set X‑dimension (pixel size of a module) and aspect ratio for Codablock‑F
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Parameters.Barcode.Codablock.AspectRatio = 15;

            // Save the generated barcode image as a BMP file
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Codablock-F barcode saved to: {outputPath}");
    }
}