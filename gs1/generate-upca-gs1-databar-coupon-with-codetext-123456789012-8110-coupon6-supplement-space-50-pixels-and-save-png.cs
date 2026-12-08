// Title: Generate UPC-A GS1 DataBar Coupon Barcode and Save as PNG
// Description: Demonstrates creating a UPC-A GS1 DataBar Coupon barcode with custom supplement spacing and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to use BarcodeGenerator with EncodeTypes.UpcaGs1DatabarCoupon, configure XDimension and supplement spacing, and export the result. Developers commonly use these APIs to produce retail coupons, inventory tags, and other GS1-compliant barcodes in various image formats.
// Prompt: Generate a UPC-A GS1 DataBar Coupon with CodeText "123456789012(8110)COUPON6" supplement space 50 pixels and save PNG.
// Tags: upc-a,gs1databarcoupon,barcode,generation,png,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a UPC-A GS1 DataBar Coupon barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "UpcA_Gs1DataBarCoupon.png");

        try
        {
            // Initialize the barcode generator with the desired symbology and code text
            using (var generator = new BarcodeGenerator(EncodeTypes.UpcaGs1DatabarCoupon, "123456789012(8110)COUPON6"))
            {
                // Optional: set the module (X) dimension to 2 pixels for finer resolution
                generator.Parameters.Barcode.XDimension.Pixels = 2f;

                // Set the supplement (coupon) spacing to 50 pixels as required
                generator.Parameters.Barcode.Coupon.SupplementSpace.Pixels = 50f;

                // Save the generated barcode image as a PNG file
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the barcode image was saved
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}