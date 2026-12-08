// Title: Compose a Code128 barcode with an embedded logo and save as TIFF
// Description: Demonstrates creating a simple logo bitmap, generating a Code128 barcode, compositing the logo into the barcode's reserved text area, and saving the result as a TIFF image.
// Category-Description: This example belongs to the Aspose.BarCode image manipulation category, illustrating how to use BarcodeGenerator, Bitmap, and Graphics classes to combine barcode graphics with custom images. Typical use cases include branding barcodes with company logos or adding visual identifiers. Developers often need to overlay graphics onto barcodes while preserving scanability.
// Prompt: Compose a local logo in the reserved text area of a Code128 barcode bitmap using a compatible graphics backend and save it as TIFF.
// Tags: code128, logo, tiff, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates a Code128 barcode, overlays a simple logo in its center, and saves the result as a TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a logo bitmap, generates a barcode, composes the images, and writes the output file.
    /// </summary>
    static void Main()
    {
        // Define output directory and file names
        string outputDir = Directory.GetCurrentDirectory();
        string barcodePath = Path.Combine(outputDir, "Code128_With_Logo.tiff");
        string logoPath = Path.Combine(outputDir, "logo.png");

        // --------------------------------------------------------------------
        // Create a simple logo bitmap (80x80 red square) and save it as PNG.
        // --------------------------------------------------------------------
        using (Bitmap logoBmp = new Bitmap(80, 80))
        {
            using (Graphics gLogo = Graphics.FromImage(logoBmp))
            {
                // Fill the entire bitmap with red color.
                gLogo.Clear(Color.Red);
            }

            // Save the logo to a temporary file (optional, not required for composition).
            logoBmp.Save(logoPath, ImageFormat.Png);
        }

        // ---------------------------------------------------------------
        // Generate a Code128 barcode image for the data "12345678".
        // ---------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            using (Bitmap barcodeBmp = generator.GenerateBarCodeImage())
            {
                // Load the previously saved logo bitmap.
                using (Bitmap logoBmp = new Bitmap(logoPath))
                {
                    // Calculate the position to center the logo on the barcode.
                    int x = (barcodeBmp.Width - logoBmp.Width) / 2;
                    int y = (barcodeBmp.Height - logoBmp.Height) / 2;

                    // Draw the logo onto the barcode image.
                    using (Graphics graphics = Graphics.FromImage(barcodeBmp))
                    {
                        graphics.DrawImage(logoBmp, x, y, logoBmp.Width, logoBmp.Height);
                    }

                    // Save the final composited image as a TIFF file.
                    barcodeBmp.Save(barcodePath, ImageFormat.Tiff);
                }
            }
        }

        // Inform the user where the output file is located.
        Console.WriteLine($"Barcode with logo saved to: {barcodePath}");
    }
}