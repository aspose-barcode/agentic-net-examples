// Title: Generate UPC-A GS1 Code128 Coupon Barcode and Save as PNG
// Description: Demonstrates creating a UPC-A GS1 Code128 Coupon barcode with a custom supplement space and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator with EncodeTypes.UpcaGs1Code128Coupon. Developers often need to generate coupon barcodes that combine UPC-A data with a GS1 Code128 supplement, adjusting dimensions such as X‑dimension and supplement space. The example shows setting these parameters and exporting the result to a common image format.
// Prompt: Create UPC-A GS1 Code128 Coupon with CodeText "123456789012(8110)COUPON3" and supplement space 30 pixels, then save PNG.
// Tags: upc-a,gs1,code128,coupon,barcode generation,aspnet,aspnet.barcode,aspose.barcode,png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a UPC-A GS1 Code128 Coupon barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode, configures its parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "UpcA_GS1Code128Coupon.png");

        try
        {
            // Initialize the barcode generator with the specific symbology and the desired code text.
            using (var generator = new BarcodeGenerator(EncodeTypes.UpcaGs1Code128Coupon, "123456789012(8110)COUPON3"))
            {
                // Set the X-dimension (module width) to 2 pixels.
                generator.Parameters.Barcode.XDimension.Pixels = 2f;

                // Configure the supplement space to 30 pixels as required for the coupon.
                generator.Parameters.Barcode.Coupon.SupplementSpace.Pixels = 30f;

                // Save the generated barcode image as a PNG file.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user that the barcode was saved successfully.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (BarCodeException ex)
        {
            // Output any errors that occurred during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}