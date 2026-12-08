// Title: Generate UPC‑A barcode with embedded GS1 Code128 coupon and 30‑pixel supplement space
// Description: Creates a UPC‑A barcode that includes a GS1 Code128 coupon and sets a 30‑pixel supplement area, then saves it as a PNG image.
// Category-Description: This example belongs to the barcode generation category, demonstrating how to configure composite symbologies and supplemental data using Aspose.BarCode. It showcases the BarcodeGenerator class with EncodeTypes for composite symbols, adjusting module size and supplement spacing, which are common tasks when creating retail or coupon barcodes. Developers often need to generate UPC‑A with embedded GS1 Code128 coupons for promotional packaging and require precise control over visual parameters.
// Prompt: Produce a UPC‑A barcode with an embedded GS1 Code128 coupon and define 30‑pixel supplement space.
// Tags: upc-a, gs1-code128-coupon, supplement-space, png, barcodegenerator, encode-types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a UPC‑A barcode with an embedded GS1 Code128 coupon,
/// configure a 30‑pixel supplement space, and save the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the system's temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "UpcA_GS1Code128Coupon.png");

        try
        {
            // Ensure the target directory exists; create it if necessary.
            string directory = Path.GetDirectoryName(outputPath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // Initialize the barcode generator for the composite UPC‑A + GS1 Code128 coupon symbology.
            using (var generator = new BarcodeGenerator(EncodeTypes.UpcaGs1Code128Coupon, "123456789012(8102)03"))
            {
                // Set the module (X‑dimension) size to 2 pixels for better readability.
                generator.Parameters.Barcode.XDimension.Pixels = 2;

                // Define a supplement space of 30 pixels between the UPC‑A and the coupon component.
                generator.Parameters.Barcode.Coupon.SupplementSpace.Pixels = 30;

                // Save the generated barcode image as a PNG file at the specified location.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the barcode image has been saved.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}