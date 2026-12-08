// Title: Barcode resolution comparison between 200 DPI and 300 DPI
// Description: Demonstrates how to set barcode image resolution using Aspose.BarCode, generate PNG images at 200 DPI and 300 DPI, and compare their file sizes.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Developers often need to control image resolution for printing or display quality, and comparing file sizes helps assess storage impact. Typical scenarios include generating high‑resolution barcodes for labels or low‑resolution versions for web use.
// Prompt: Set barcode resolution to 200 DPI, generate image, and compare file size against 300 DPI version.
// Tags: barcode, resolution, png, code128, aspose.barcode, image-generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates setting barcode resolution and comparing generated image file sizes.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates barcodes at two resolutions, saves them, and reports size differences.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary output directory
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeResolutionDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define file paths for the two DPI versions
        string path200 = Path.Combine(outputDir, "barcode_200dpi.png");
        string path300 = Path.Combine(outputDir, "barcode_300dpi.png");
        string codeText = "1234567890";

        // Generate barcode image at 200 DPI
        using (var generator200 = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            generator200.Parameters.Resolution = 200f; // Set resolution to 200 DPI
            generator200.Save(path200, BarCodeImageFormat.Png); // Save as PNG
        }

        // Generate barcode image at 300 DPI
        using (var generator300 = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            generator300.Parameters.Resolution = 300f; // Set resolution to 300 DPI
            generator300.Save(path300, BarCodeImageFormat.Png); // Save as PNG
        }

        // Retrieve file sizes for comparison
        long size200 = new FileInfo(path200).Length;
        long size300 = new FileInfo(path300).Length;

        // Output the sizes to the console
        Console.WriteLine($"200 DPI barcode size: {size200} bytes");
        Console.WriteLine($"300 DPI barcode size: {size300} bytes");

        // Compare and report which image is larger
        if (size200 > size300)
            Console.WriteLine("200 DPI image is larger.");
        else if (size300 > size200)
            Console.WriteLine("300 DPI image is larger.");
        else
            Console.WriteLine("Both images have the same size.");

        // Optional cleanup (commented out)
        // File.Delete(path200);
        // File.Delete(path300);
        // Directory.Delete(outputDir);
    }
}