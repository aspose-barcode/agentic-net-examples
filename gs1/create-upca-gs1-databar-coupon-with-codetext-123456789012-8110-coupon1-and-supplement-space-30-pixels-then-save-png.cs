// Title: Generate UPC-A GS1 DataBar Coupon Barcode with Supplement Space
// Description: Demonstrates creating a UPC-A GS1 DataBar Coupon barcode, setting a 30‑pixel supplement space, and saving it as a PNG image.
// Category-Description: This example belongs to the barcode generation category of Aspose.BarCode for .NET. It shows how to use the BarcodeGenerator class with EncodeTypes.UpcaGs1DatabarCoupon, configure barcode parameters such as supplement space, and export the result to common image formats. Developers creating retail coupons, promotional labels, or GS1‑compliant barcodes often need to adjust supplement spacing and output the barcode as PNG for web or print use.
// Prompt: Create UPC-A GS1 DataBar Coupon with CodeText "123456789012(8110)COUPON1" and supplement space 30 pixels, then save PNG.
// Tags: upc-a, gs1-databar, coupon, barcode-generation, png, aspose.barcode, supplement-space

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a UPC-A GS1 DataBar Coupon barcode,
/// applies a 30‑pixel supplement space, and saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        try
        {
            // Define the output file name.
            string outputPath = "upc_a_gs1_databar_coupon.png";

            // Initialize the barcode generator with the desired symbology and code text.
            using (var generator = new BarcodeGenerator(EncodeTypes.UpcaGs1DatabarCoupon, "123456789012(8110)COUPON1"))
            {
                // Configure the supplement space to 30 pixels.
                generator.Parameters.Barcode.Coupon.SupplementSpace.Pixels = 30f;

                // Save the generated barcode image as PNG.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the barcode image was saved.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}