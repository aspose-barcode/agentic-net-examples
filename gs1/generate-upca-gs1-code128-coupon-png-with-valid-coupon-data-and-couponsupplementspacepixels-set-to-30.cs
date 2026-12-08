// Title: Generate UPC-A GS1 Code128 Coupon Barcode as PNG
// Description: Creates a UPC-A GS1 Code128 Coupon barcode image with custom supplement space and saves it as a PNG file.
// Category-Description: This example demonstrates the use of Aspose.BarCode's generation API to produce a UPC-A GS1 Code128 Coupon symbology. It showcases the BarcodeGenerator class with EncodeTypes.UpcaGs1Code128Coupon, configuring barcode dimensions and the Coupon.SupplementSpace property. Typical scenarios include creating retail coupons or promotional barcodes where a supplemental numeric field is required. Developers working with barcode creation for retail, logistics, or marketing can refer to this pattern for quick implementation.
// Prompt: Generate a UPC-A GS1 Code128 Coupon PNG with valid coupon data and Coupon.SupplementSpace.Pixels set to 30.
// Tags: upc-a, gs1, code128, coupon, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a UPC-A GS1 Code128 Coupon barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures dimensions, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "UpcA_GS1Code128Coupon.png");

        // Initialize the barcode generator with the specific symbology and data string
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.UpcaGs1Code128Coupon, "012345678905(8102)03"))
        {
            // Set the X-dimension (module width) to 2 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Set the supplement space (gap before the supplemental data) to 30 pixels
            generator.Parameters.Barcode.Coupon.SupplementSpace.Pixels = 30;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}