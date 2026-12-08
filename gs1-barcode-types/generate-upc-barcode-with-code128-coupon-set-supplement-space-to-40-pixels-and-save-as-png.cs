// Title: Generate UPC‑A barcode with Code128 coupon and custom supplement spacing
// Description: Creates a UPC‑A barcode that includes a GS1 Code128 coupon, sets the supplement spacing to 40 pixels, and saves the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator with EncodeTypes.UpcaGs1Code128Coupon. It shows configuring barcode parameters such as X‑dimension and coupon supplement spacing, then exporting to a common image format. Developers working on retail labeling, coupon integration, or any scenario requiring combined UPC‑A and Code128 data will find these patterns useful.
// Prompt: Generate a UPC‑A barcode with a Code128 coupon, set supplement space to 40 pixels, and save as PNG.
// Tags: upc-a, code128, coupon, supplement spacing, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a UPC‑A barcode with an embedded Code128 coupon,
/// configuring supplement spacing, and saving the image as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates and saves the barcode image.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "UpcA_Code128Coupon.png");

        try
        {
            // Initialize the generator for a UPC‑A barcode that includes a GS1 Code128 coupon.
            // The sample text contains the AI (8110) followed by a short offer code.
            using (var generator = new BarcodeGenerator(EncodeTypes.UpcaGs1Code128Coupon, "123456789012(8110)ASPOSE"))
            {
                // Optional: define the module (X‑dimension) size in pixels.
                generator.Parameters.Barcode.XDimension.Pixels = 2f;

                // Set the spacing between the main barcode and the coupon supplement to 40 pixels.
                generator.Parameters.Barcode.Coupon.SupplementSpace.Pixels = 40f;

                // Save the generated barcode as a PNG image to the specified path.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the barcode image was saved.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (BarCodeException ex)
        {
            // Output any errors that occur during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}