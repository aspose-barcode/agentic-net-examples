// Title: Generate UPC-A DataBar Coupon barcode with custom supplement spacing
// Description: Demonstrates how to create a UPC-A GS1 DataBar Coupon barcode, set the supplement spacing to 30 pixels, and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and coupon parameters. Developers often need to customize supplement spacing for DataBar coupons to meet printing specifications, and this snippet shows the typical workflow for setting parameters and exporting the barcode image.
// Prompt: Set Parameters.Barcode.Coupon.SupplementSpace.Pixels to 30 for the UPC-A DataBar Coupon before saving PNG.
// Tags: upc-a, databar, coupon, supplement spacing, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a UPC-A GS1 DataBar Coupon barcode with a custom supplement spacing and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures supplement spacing, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "UpcaDatabarCoupon.png");

        // Barcode data including the coupon extension
        string codeText = "123456789012(8110)ASPOSE";

        // Initialize the generator for UPC-A GS1 DataBar Coupon symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.UpcaGs1DatabarCoupon, codeText))
        {
            // Set the supplement spacing to 30 pixels
            generator.Parameters.Barcode.Coupon.SupplementSpace.Pixels = 30f;

            // Save the generated barcode as a PNG file
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputFile}");
    }
}