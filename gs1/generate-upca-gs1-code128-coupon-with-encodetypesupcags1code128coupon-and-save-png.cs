// Title: Generate UPC-A GS1 Code128 Coupon Barcode and Save as PNG
// Description: This example creates a UPC-A GS1 Code128 coupon barcode using Aspose.BarCode and saves it as a PNG file.
// Category-Description: Demonstrates barcode generation with Aspose.BarCode, focusing on the EncodeTypes.UpcaGs1Code128Coupon symbology. It showcases how to configure barcode parameters, such as X-dimension, and persist the result in a common image format. Developers working with retail coupons, inventory labeling, or GS1 standards can use this pattern to produce high‑quality barcode images for printing or digital distribution.
// Prompt: Generate a UPC-A GS1 Code128 Coupon with EncodeTypes.UpcaGs1Code128Coupon and save PNG.
// Tags: barcode, upc-a, gs1, code128, coupon, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a UPC-A GS1 Code128 coupon barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file path in the system's temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "UpcA_Gs1Code128Coupon.png");

        // Create a BarcodeGenerator for the UPC-A GS1 Code128 coupon symbology with the desired data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.UpcaGs1Code128Coupon, "123456789012(8102)03"))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}