// Title: Generate UPC-A GS1 DataBar Coupon Barcode and Save as PNG
// Description: Demonstrates creating a UPC-A GS1 DataBar Coupon barcode with a specific supplement space and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator with EncodeTypes.UpcaGs1DatabarCoupon. It illustrates setting barcode parameters such as supplement space and exporting the result to a common image format. Developers working with retail or coupon barcodes can reference this pattern for creating GS1 DataBar Coupon symbols.
// Prompt: Create UPC-A GS1 DataBar Coupon with CodeText "123456789012(8110)COUPON2" and supplement space 50 pixels, then save PNG.
// Tags: upc-a, gs1databar, coupon, barcode generation, png, aspose.barcode, barcodegenerator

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
    /// Entry point of the application. Generates the barcode, configures supplement space, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "UpcA_Gs1DataBarCoupon.png");

        // Initialize the barcode generator with the desired symbology and code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.UpcaGs1DatabarCoupon, "123456789012(8110)COUPON2"))
        {
            // Set the supplement space to 50 pixels as required for the coupon barcode.
            generator.Parameters.Barcode.Coupon.SupplementSpace.Pixels = 50f;

            // Save the generated barcode image in PNG format to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}