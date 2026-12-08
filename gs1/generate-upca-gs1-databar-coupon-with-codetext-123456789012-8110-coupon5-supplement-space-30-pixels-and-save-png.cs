// Title: Generate UPC-A GS1 DataBar Coupon Barcode and Save as PNG
// Description: Demonstrates how to create a UPC-A GS1 DataBar Coupon barcode with a custom supplement space and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator with EncodeTypes.UpcaGs1DatabarCoupon. It illustrates typical retail coupon scenarios where developers need to embed supplemental data and control barcode dimensions. Key API classes include BarcodeGenerator, EncodeTypes, and BarCodeImageFormat, which are commonly used for creating and exporting barcodes in various formats.
// Prompt: Generate a UPC-A GS1 DataBar Coupon with CodeText "123456789012(8110)COUPON5" supplement space 30 pixels and save PNG.
// Tags: upc-a, gs1databarcoupon, barcode, generation, png, aspose.barcode, xdimension, supplementspace

using System;
using System.IO;
using Aspose.BarCode;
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
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "UpcA_Gs1DataBarCoupon.png");

        // Create a BarcodeGenerator for UPC-A GS1 DataBar Coupon with the specified code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.UpcaGs1DatabarCoupon, "123456789012(8110)COUPON5"))
        {
            // Set the X-dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure the supplement space to 30 pixels.
            generator.Parameters.Barcode.Coupon.SupplementSpace.Pixels = 30f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}