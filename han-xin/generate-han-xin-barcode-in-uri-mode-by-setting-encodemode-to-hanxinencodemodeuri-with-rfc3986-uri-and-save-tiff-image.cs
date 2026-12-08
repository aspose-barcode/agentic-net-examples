// Title: Generate Han Xin barcode in URI mode and save as TIFF
// Description: Demonstrates creating a Han Xin barcode with URI encoding (RFC3986) and saving it as a TIFF image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with HanXin symbology. It shows setting the HanXinEncodeMode to URI for encoding web addresses, a common requirement for applications that need machine-readable links. Developers often need to generate barcodes for URLs and store them in high‑resolution image formats like TIFF for printing or archival purposes.
// Prompt: Generate a Han Xin barcode in URI mode by setting EncodeMode to HanXinEncodeMode.URI with RFC3986 URI and save TIFF image.
// Tags: hanxin, uri, barcode, generation, tiff, aspnet, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Han Xin barcode in URI mode and saves it as a TIFF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode and writes it to the output folder.
    /// </summary>
    static void Main()
    {
        // Define the URI to encode (RFC 3986 compliant)
        string uri = "https://www.example.com/search?query=aspnet";

        // Prepare the output directory and file path
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "HanXin_URI.tif");

        // Generate Han Xin barcode in URI mode and save as TIFF
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, uri))
        {
            // Set the encoding mode to URI for Han Xin symbology
            generator.Parameters.Barcode.HanXin.EncodeMode = HanXinEncodeMode.URI;

            // Save the generated barcode image in TIFF format
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Han Xin barcode saved to: {outputPath}");
    }
}