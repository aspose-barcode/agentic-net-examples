// Title: Generate Han Xin Barcode in URI Mode and Save as JPEG
// Description: This example creates a Han Xin barcode encoding a URI and saves it as a JPEG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class with Han Xin symbology. Shows how to set the Han Xin encode mode to URI, specify the data, and export the result to a JPEG file. Useful for developers needing to embed web links in high‑density 2‑D barcodes for mobile scanning or inventory systems.
// Prompt: Generate a Han Xin barcode in URI mode with URI “https://example.com/path?query=1” and save JPEG.
// Tags: hanxin,uri,barcode,generation,jpeg,aspose.barcode,encode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Han Xin barcode in URI mode and saves it as a JPEG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the URI to be encoded in the barcode.
        string uri = "https://example.com/path?query=1";

        // Build the full output path for the generated JPEG image.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "HanXinUri.jpg");

        // Create a BarcodeGenerator for Han Xin symbology with the specified data.
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, uri))
        {
            // Set the Han Xin encode mode to URI to indicate the data type.
            generator.Parameters.Barcode.HanXin.EncodeMode = HanXinEncodeMode.URI;

            // Save the generated barcode image as a JPEG file.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Han Xin barcode saved to: {outputPath}");
    }
}