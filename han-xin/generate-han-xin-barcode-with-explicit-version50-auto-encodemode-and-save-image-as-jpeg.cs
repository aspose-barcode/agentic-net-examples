// Title: Generate Han Xin Barcode with Version 50 and Auto Encode Mode
// Description: This example creates a Han Xin barcode using Aspose.BarCode, sets the version to 50 and encode mode to Auto, then saves the result as a JPEG image.
// Category-Description: Demonstrates barcode generation using Aspose.BarCode's BarcodeGenerator for the Han Xin symbology. Shows how to configure specific Han Xin parameters such as version and encode mode, and how to export the barcode to a JPEG file. Useful for developers needing high‑density 2‑D barcodes in .NET applications.
// Prompt: Generate a Han Xin barcode with explicit Version50, Auto EncodeMode, and save image as JPEG.
// Tags: hanxin,barcode,generation,jpeg,aspose.barcode,encode-mode,version50

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Han Xin barcode with specific settings and saves it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output JPEG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "HanXin_Version50.jpg");

        // Initialize the barcode generator for Han Xin symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, "Sample123"))
        {
            // Set the Han Xin specific parameters:
            // - EncodeMode: automatically choose the best encoding.
            // - Version: explicitly use Version 50 for higher data capacity.
            generator.Parameters.Barcode.HanXin.EncodeMode = HanXinEncodeMode.Auto;
            generator.Parameters.Barcode.HanXin.Version = HanXinVersion.Version50;

            // Save the generated barcode image as a JPEG file.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Han Xin barcode saved to: {outputPath}");
    }
}