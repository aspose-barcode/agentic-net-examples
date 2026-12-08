// Title: Generate Han Xin barcode with specific version and auto encode mode
// Description: Demonstrates creating a Han Xin barcode using Aspose.BarCode, setting Version01 and Auto encode mode, and saving it as a BMP image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure Han Xin symbology parameters such as version and encode mode. It uses the BarcodeGenerator class and related parameter objects, a common task for developers needing high‑density 2‑D barcodes in .NET applications.
// Prompt: Generate a Han Xin barcode with explicit Version01, Auto EncodeMode, and save image as BMP.
// Tags: hanxin, barcode, generation, bmp, aspnet, aspose.barcode, version01, auto-encodemode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Han Xin barcode with specific version and auto encode mode, then saving it as a BMP file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode and writes it to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output BMP file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "HanXin.bmp");

        // Initialize the barcode generator with Han Xin symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, "Sample123"))
        {
            // Set the Han Xin version to Version01.
            generator.Parameters.Barcode.HanXin.Version = HanXinVersion.Version01;

            // Configure the encode mode to automatically select the optimal mode.
            generator.Parameters.Barcode.HanXin.EncodeMode = HanXinEncodeMode.Auto;

            // Save the generated barcode as a BMP image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Bmp);

            // Output the location of the saved barcode image.
            Console.WriteLine($"Han Xin barcode saved to: {outputPath}");
        }
    }
}