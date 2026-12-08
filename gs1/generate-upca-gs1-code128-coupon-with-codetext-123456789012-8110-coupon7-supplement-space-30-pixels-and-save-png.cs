// Title: Generate UPC-A GS1 Code128 Coupon barcode and save as PNG
// Description: Demonstrates creating a UPC-A GS1 Code128 Coupon barcode with a custom supplement space and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator with EncodeTypes.UpcaGs1Code128Coupon. It shows setting barcode parameters such as supplement space and exporting the result to common image formats. Developers working with retail coupons, GS1 standards, or custom barcode layouts can reference this pattern for similar implementations.
// Prompt: Generate a UPC-A GS1 Code128 Coupon with CodeText "123456789012(8110)COUPON7" supplement space 30 pixels and save PNG.
// Tags: upc-a,gs1,code128,coupon,barcode generation,aspnet,aspose.barcode,png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Entry point for the barcode generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a UPC-A GS1 Code128 Coupon barcode and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "UpcA_GS1Code128Coupon.png");

        try
        {
            // Initialize the barcode generator with the desired symbology and code text.
            using (var generator = new BarcodeGenerator(EncodeTypes.UpcaGs1Code128Coupon, "123456789012(8110)COUPON7"))
            {
                // Set the supplement space to 30 pixels.
                generator.Parameters.Barcode.Coupon.SupplementSpace.Pixels = 30f;

                // Save the generated barcode as a PNG image.
                generator.Save(outputPath, BarCodeImageFormat.Png);

                // Inform the user that the barcode was saved successfully.
                Console.WriteLine($"Barcode saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}