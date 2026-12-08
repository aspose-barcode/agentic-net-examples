// Title: Generate UPC-A GS1 Code128 Coupon Barcode and Save as PNG
// Description: Demonstrates how to create a UPC‑A GS1 Code128 Coupon barcode using Aspose.BarCode and save it as a PNG image. Useful for generating coupon barcodes for retail applications.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on symbology creation with the BarcodeGenerator class. It shows typical usage of EncodeTypes, setting barcode parameters such as X‑Dimension, and exporting the result to common image formats. Developers often need similar snippets when integrating barcode creation into e‑commerce, inventory, or promotional systems.
// Prompt: Create UPC-A GS1 Code128 Coupon barcode with CodeText "123456789012(8110)DEMO" and save PNG.
// Tags: upc-a, gs1, code128, coupon, barcode generation, png, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a UPC‑A GS1 Code128 Coupon barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "UpcA_GS1_Code128_Coupon.png");

        try
        {
            // Create a barcode generator for the UPC-A GS1 Code128 Coupon symbology with the specified code text.
            using (var generator = new BarcodeGenerator(EncodeTypes.UpcaGs1Code128Coupon, "123456789012(8110)DEMO"))
            {
                // Set the X-dimension (module width) to 2 pixels for better readability.
                generator.Parameters.Barcode.XDimension.Pixels = 2f;

                // Save the generated barcode as a PNG image to the output path.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user that the barcode was saved successfully.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation or saving.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}