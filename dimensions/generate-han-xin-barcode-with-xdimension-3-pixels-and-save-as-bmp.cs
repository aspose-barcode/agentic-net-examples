// Title: Generate Han Xin Barcode and Save as BMP
// Description: This example creates a Han Xin barcode with a module size of 3 pixels and saves it as a BMP image file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class with EncodeTypes.HanXin. Shows how to configure barcode parameters such as XDimension (module size) and export the result to a BMP image. Useful for developers needing to create high‑density 2‑D barcodes for printing, labeling, or digital display.
// Prompt: Generate a Han Xin barcode with XDimension 3 pixels and save as BMP.
// Tags: hanxin, barcode, generation, xdimension, bmp, aspose.barcode, imageformat

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Han Xin barcode with a specific XDimension
/// and saves it as a BMP image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output BMP file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "HanXinBarcode.bmp");

        // Create a BarcodeGenerator for the Han Xin symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, "Sample123"))
        {
            // Set the module (XDimension) size to 3 pixels.
            generator.Parameters.Barcode.XDimension.Point = 3f;

            // Save the generated barcode as a BMP image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Han Xin barcode saved to: {outputPath}");
    }
}