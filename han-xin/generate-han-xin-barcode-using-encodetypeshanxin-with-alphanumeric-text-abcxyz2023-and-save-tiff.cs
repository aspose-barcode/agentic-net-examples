// Title: Generate Han Xin Barcode and Save as TIFF
// Description: This example creates a Han Xin 2D barcode from an alphanumeric string and saves it as a TIFF image file.
// Category-Description: Demonstrates Aspose.BarCode generation of 2D barcodes using the BarcodeGenerator class with EncodeTypes.HanXin. Typical use cases include encoding alphanumeric data for inventory, tracking, or document management. Developers often need to configure the barcode type, set the code text, and export the result to common image formats such as TIFF, PNG, or JPEG.
// Prompt: Generate a Han Xin barcode using EncodeTypes.HanXin with alphanumeric text “ABC-XYZ-2023” and save TIFF.
// Tags: hanxin,barcode,generation,tiff,aspose.barcode,encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Han Xin barcode and saves it as a TIFF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output TIFF file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "HanXinBarcode.tiff");

        // The alphanumeric text to encode in the barcode.
        string codeText = "ABC-XYZ-2023";

        // Initialize the BarcodeGenerator with Han Xin symbology and the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, codeText))
        {
            // Save the generated barcode image to the specified path in TIFF format.
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Output the location of the saved barcode image to the console.
        Console.WriteLine($"Han Xin barcode saved to: {outputPath}");
    }
}