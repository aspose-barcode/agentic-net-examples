// Title: Generate Han Xin Barcode and Save as JPEG
// Description: Demonstrates creating a Han Xin barcode with sample data and saving it as a JPEG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.HanXin to produce 2‑D barcodes. Typical use cases include encoding Chinese characters or custom data for inventory, tracking, or authentication. Developers often need to generate barcodes programmatically and export them to common image formats such as JPEG, PNG, or BMP.
// Prompt: Create a Han Xin barcode with data "HanXinSample" and save as JPEG.
// Tags: hanxin, barcode, generation, jpeg, aspose.barcode, encode types, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a Han Xin barcode and saving it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output JPEG file
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "HanXinSample.jpg");

        // Initialize the barcode generator with Han Xin symbology and the desired data
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, "HanXinSample"))
        {
            // Save the generated barcode as a JPEG image
            generator.Save(outputFile, BarCodeImageFormat.Jpeg);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Han Xin barcode saved to: {outputFile}");
    }
}