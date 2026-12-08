// Title: Generate Han Xin Barcode with Version 84 and Save as PNG
// Description: This example creates a Han Xin barcode using version 84, encodes a sample string, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for the Han Xin symbology. Shows how to configure barcode parameters such as the Han Xin version, generate the barcode image, and save it to a file. Useful for developers needing high‑density 2‑D barcodes in .NET applications, covering classes like BarcodeGenerator, EncodeTypes, and BarCodeImageFormat.
// Prompt: Generate a Han Xin barcode specifying Version84 via Parameters.Barcode.HanXin.Version and save image.
// Tags: hanxin,barcode,generation,version84,png,aspose.barcode,csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Han Xin barcode (Version 84) and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the temporary output directory for the generated barcode image.
        string outputDir = Path.Combine(Path.GetTempPath(), "HanXinExample");

        // Ensure the output directory exists.
        Directory.CreateDirectory(outputDir);

        // Build the full file path for the PNG image.
        string outputPath = Path.Combine(outputDir, "HanXin_V84.png");

        // Initialize the barcode generator with Han Xin symbology and sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, "Sample123"))
        {
            // Set the specific Han Xin version to Version84.
            generator.Parameters.Barcode.HanXin.Version = HanXinVersion.Version84;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}