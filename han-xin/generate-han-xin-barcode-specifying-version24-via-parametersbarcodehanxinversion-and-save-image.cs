// Title: Generate Han Xin Barcode with Version 24 and Save as PNG
// Description: This example creates a Han Xin barcode using version 24, encodes a sample string, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for the Han Xin symbology. Shows how to configure barcode parameters such as the Han Xin version, render the barcode to a memory stream, and write the image to disk. Useful for developers needing to produce high‑density 2‑D barcodes in .NET applications using the BarcodeGenerator, Parameters, and BarCodeImageFormat classes.
// Prompt: Generate a Han Xin barcode specifying Version24 via Parameters.Barcode.HanXin.Version and save image.
// Tags: hanxin,barcode,generation,version24,png,aspose.barcode,net

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Han Xin barcode (Version 24) and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures version, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "HanXin_Version24.png");

        // Initialize the barcode generator with Han Xin symbology and sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, "1234567890"))
        {
            // Set the specific Han Xin version to Version24.
            generator.Parameters.Barcode.HanXin.Version = HanXinVersion.Version24;

            // Render the barcode to a memory stream in PNG format.
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);

                // Write the PNG bytes from the memory stream to the output file.
                File.WriteAllBytes(outputPath, ms.ToArray());
            }
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Han Xin barcode saved to: {outputPath}");
    }
}