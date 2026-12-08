// Title: Generate low‑resolution Code128 barcode with AutoSizeMode disabled
// Description: Demonstrates how to disable auto‑sizing, set a custom X‑dimension, and create a PNG barcode optimized for low‑resolution screens.
// Category-Description: Shows Aspose.BarCode barcode generation basics, covering BarcodeGenerator, EncodeTypes, and image output settings. Typical use cases include creating barcodes for web or mobile displays where screen DPI is limited. Developers often need to control size, resolution, and dimensions to ensure readability on low‑resolution devices.
// Prompt: Set AutoSizeMode to None, assign XDimension, and generate a barcode suitable for low‑resolution screen display.
// Tags: code128, barcode generation, low-resolution, autosizemode, xdimension, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code128 barcode image suitable for low‑resolution displays.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, saves it as PNG, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists.
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG file.
        string outPath = Path.Combine(outputDir, "LowResBarcode.png");

        // Create a BarcodeGenerator for Code128 with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345"))
        {
            // Disable automatic size adjustment.
            generator.Parameters.AutoSizeMode = AutoSizeMode.None;

            // Set the X‑dimension (module width) to 2 pixels for better visibility on low DPI screens.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Define the image resolution (96 DPI is typical for screen display).
            generator.Parameters.Resolution = 96f;

            // Save the barcode as a PNG image.
            generator.Save(outPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outPath}");
    }
}