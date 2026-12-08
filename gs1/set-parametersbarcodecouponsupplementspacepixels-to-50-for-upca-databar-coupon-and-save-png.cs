// Title: Generate UPC-A DataBar Coupon Barcode with Custom Supplement Space
// Description: Demonstrates how to create a UPC-A GS1 DataBar Coupon barcode, set the supplement space to 50 pixels, and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and the Coupon parameters to customize DataBar symbologies. Developers often need to adjust supplement spacing for coupons and other composite barcodes, then export the result to common image formats such as PNG.
// Prompt: Set Parameters.Barcode.Coupon.SupplementSpace.Pixels to 50 for the UPC-A DataBar Coupon and save PNG.
// Tags: upc-a, databar, coupon, barcode, generation, supplementspace, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a UPC-A GS1 DataBar Coupon barcode,
/// configures the supplement space, and saves the image as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "UpcADataBarCoupon.png");

        // Create a barcode generator for UPC-A GS1 DataBar Coupon with sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.UpcaGs1DatabarCoupon, "123456789012(8110)ASPOSE"))
        {
            // Set the supplement space to 50 pixels as required.
            generator.Parameters.Barcode.Coupon.SupplementSpace.Pixels = 50f;

            // Save the generated barcode image in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}