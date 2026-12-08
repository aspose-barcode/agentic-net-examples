// Title: Generate UPC-A GS1 Code128 Coupon barcode with supplement space
// Description: Demonstrates how to create a UPC-A GS1 Code128 Coupon barcode using Aspose.BarCode, set a 50‑pixel supplement space, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on GS1‑compliant symbologies. It showcases the use of BarcodeGenerator, EncodeTypes, and barcode parameter settings such as Coupon.SupplementSpace and XDimension. Developers often need to generate coupons or retail barcodes with custom supplement spacing for printing and scanning applications.
// Prompt: Create UPC-A GS1 Code128 Coupon with CodeText "123456789012(8110)COUPON4" and supplement space 50 pixels, then save PNG.
// Tags: upc-a, gs1, code128, coupon, barcode, generation, png, aspose.barcode, supplement-space

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.Common;

/// <summary>
/// Demonstrates generating a UPC-A GS1 Code128 Coupon barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures supplement space and X‑dimension, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "UpcGs1Code128Coupon.png");

        try
        {
            // Initialize the barcode generator with the desired symbology and code text.
            using (var generator = new BarcodeGenerator(EncodeTypes.UpcaGs1Code128Coupon, "123456789012(8110)COUPON4"))
            {
                // Set the supplement space to 50 pixels.
                generator.Parameters.Barcode.Coupon.SupplementSpace.Pixels = 50f;

                // Optional: adjust the X‑dimension for better visual clarity.
                generator.Parameters.Barcode.XDimension.Pixels = 2f;

                // Save the generated barcode as a PNG image.
                generator.Save(outputPath, BarCodeImageFormat.Png);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
        }
        // Handle GS1 validation errors specifically.
        catch (GS1ValidationException ex)
        {
            Console.WriteLine($"GS1 validation error: {ex.Message}");
        }
        // Handle any other unexpected errors.
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}