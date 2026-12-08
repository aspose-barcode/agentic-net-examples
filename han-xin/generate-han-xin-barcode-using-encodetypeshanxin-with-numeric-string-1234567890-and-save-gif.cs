// Title: Generate Han Xin Barcode and Save as GIF
// Description: This example creates a Han Xin 2‑D barcode from a numeric string and saves it as a GIF image file.
// Category-Description: Demonstrates Aspose.BarCode generation of 2‑D barcodes using the BarcodeGenerator class with EncodeTypes.HanXin. Typical use cases include encoding data for inventory, tracking, or authentication where a compact, high‑density barcode is required. Developers often need to configure the symbology, provide the data string, and export the result to common image formats such as GIF, PNG, or JPEG.
// Prompt: Generate a Han Xin barcode using EncodeTypes.HanXin with numeric string “1234567890” and save GIF.
// Tags: hanxin,barcode,generation,gif,aspose.barcode,encodetypes

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Han Xin barcode and saves it as a GIF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output GIF file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "HanXin.gif");

        // Initialize the BarcodeGenerator with Han Xin symbology and the numeric data string.
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, "1234567890"))
        {
            // Save the generated barcode image to the specified path in GIF format.
            generator.Save(outputPath, BarCodeImageFormat.Gif);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Han Xin barcode saved to: {outputPath}");
    }
}