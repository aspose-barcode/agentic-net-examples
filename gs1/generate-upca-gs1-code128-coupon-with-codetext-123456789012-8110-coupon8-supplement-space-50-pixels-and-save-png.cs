// Title: Generate UPC-A GS1 Code128 Coupon barcode and save as PNG
// Description: Demonstrates creating a UPC-A GS1 Code128 Coupon barcode with a 50‑pixel supplement space and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator with EncodeTypes.UpcaGs1Code128Coupon. It shows setting barcode parameters such as supplement space and exporting the result to a PNG file. Developers working with retail coupons, GS1 standards, or custom barcode layouts can use similar code to create and customize barcode images.
// Prompt: Generate a UPC-A GS1 Code128 Coupon with CodeText "123456789012(8110)COUPON8" supplement space 50 pixels and save PNG.
// Tags: upc-a, gs1, code128, coupon, barcode generation, png, aspose.barcode, supplementspace

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a UPC-A GS1 Code128 Coupon barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures supplement space, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file name and the barcode text.
        string outputPath = "UpcA_GS1Code128Coupon.png";
        string codeText = "123456789012(8110)COUPON8";

        try
        {
            // Initialize the barcode generator with the specific symbology and text.
            using (var generator = new BarcodeGenerator(EncodeTypes.UpcaGs1Code128Coupon, codeText))
            {
                // Set the supplement space to 50 pixels.
                generator.Parameters.Barcode.Coupon.SupplementSpace.Pixels = 50f;

                // Save the generated barcode as a PNG image.
                generator.Save(outputPath, BarCodeImageFormat.Png);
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