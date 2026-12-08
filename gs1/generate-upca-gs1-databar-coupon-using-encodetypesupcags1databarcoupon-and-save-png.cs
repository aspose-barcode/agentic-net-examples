// Title: Generate UPC-A GS1 DataBar Coupon and Save as PNG
// Description: Demonstrates how to create a UPC-A GS1 DataBar Coupon barcode using Aspose.BarCode and save it as a PNG image.
// Category-Description: This example belongs to the barcode generation category of Aspose.BarCode. It showcases the use of EncodeTypes.UpcaGs1DatabarCoupon with the BarcodeGenerator class to produce GS1 DataBar Coupon symbols, a common requirement for retail coupons and promotional labels. Developers working with barcode creation, especially for UPC-A and GS1 DataBar symbologies, can refer to this pattern for setting dimensions and exporting images.
// Prompt: Generate a UPC-A GS1 DataBar Coupon using EncodeTypes.UpcaGs1DatabarCoupon and save PNG.
// Tags: upc-a, gs1-databar, coupon, barcode generation, png, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a UPC-A GS1 DataBar Coupon barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory (creates "Output" folder in the current working directory)
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "UpcaGs1DatabarCoupon.png");

        // Barcode data: 12‑digit UPC-A code with GS1 DataBar coupon AI (8110) and sample coupon text
        string codeText = "123456789012(8110)ASPOSE";

        // Initialize the barcode generator with the specific symbology and data
        using (var generator = new BarcodeGenerator(EncodeTypes.UpcaGs1DatabarCoupon, codeText))
        {
            // Configure the module (X) dimension to control barcode size (2 pixels per module)
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}