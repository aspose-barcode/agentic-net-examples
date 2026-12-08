// Title: Generate UPC-A DataBar Coupon barcode and overlay logo
// Description: Demonstrates creating a UPC‑A barcode with a GS1 DataBar coupon symbology, saving it, and then compositing a simple logo onto the barcode using System.Drawing.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and image manipulation category. It shows how to use the BarcodeGenerator class with EncodeTypes.UpcaGs1DatabarCoupon, adjust barcode parameters, and combine the generated bitmap with custom graphics via Aspose.Drawing. Developers often need to embed branding or logos into barcodes for marketing or product packaging, and this snippet illustrates the typical workflow of generating a barcode image, drawing additional graphics, and saving the final result.
// Prompt: Generate a UPC‑A barcode with a DataBar coupon, then combine it with a logo using System.Drawing graphics.
// Tags: upc-a, databar, coupon, barcode generation, logo overlay, aspose.barcode, aspose.drawing, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a UPC‑A DataBar coupon barcode and overlaying a logo.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, creates a logo, composites them, and saves the images.
    /// </summary>
    static void Main()
    {
        // Define file paths for the intermediate barcode image and the final image with logo
        string barcodePath = "upc_a_databar_coupon.png";
        string finalPath = "upc_a_databar_coupon_with_logo.png";

        // Create a BarcodeGenerator for UPC-A GS1 DataBar Coupon with sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.UpcaGs1DatabarCoupon, "123456789012(8110)ASPOSE"))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Generate the barcode bitmap
            using (Bitmap barcodeBmp = generator.GenerateBarCodeImage())
            {
                // Save the raw barcode image (optional step for inspection)
                barcodeBmp.Save(barcodePath, ImageFormat.Png);

                // Create a simple logo bitmap (100x100 red square with white "LOGO" text)
                using (Bitmap logoBmp = new Bitmap(100, 100))
                {
                    // Draw the logo graphics onto the logo bitmap
                    using (Graphics logoGraphics = Graphics.FromImage(logoBmp))
                    {
                        // Fill background with red
                        logoGraphics.Clear(Color.Red);
                        // Draw white "LOGO" text centered vertically
                        using (Font font = new Font("Arial", 12f, FontStyle.Bold))
                        {
                            logoGraphics.DrawString("LOGO", font, Brushes.White, new PointF(10f, 40f));
                        }
                    }

                    // Calculate position to center the logo on the barcode image
                    int x = (barcodeBmp.Width - logoBmp.Width) / 2;
                    int y = (barcodeBmp.Height - logoBmp.Height) / 2;

                    // Composite the logo onto the barcode bitmap
                    using (Graphics graphics = Graphics.FromImage(barcodeBmp))
                    {
                        graphics.DrawImage(logoBmp, x, y, logoBmp.Width, logoBmp.Height);
                    }

                    // Save the final image that includes the logo
                    barcodeBmp.Save(finalPath, ImageFormat.Png);
                }
            }
        }

        // Output the full paths of the generated files
        Console.WriteLine($"Barcode saved to: {Path.GetFullPath(barcodePath)}");
        Console.WriteLine($"Barcode with logo saved to: {Path.GetFullPath(finalPath)}");
    }
}