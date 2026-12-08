// Title: Generate QR Code with Centered Logo Overlay
// Description: Demonstrates creating a QR Code barcode, drawing a simple logo bitmap, and overlaying it at the center of the QR code image.
// Category-Description: This example belongs to the Aspose.BarCode generation and image manipulation category. It showcases the use of BarcodeGenerator (Aspose.BarCode.Generation) to create a QR code, and Aspose.Drawing to compose graphics, a common requirement for branding QR codes with company logos. Developers often need to generate barcodes, customize their appearance, and export them to standard image formats such as PNG.
// Prompt: Generate QR Code barcode and overlay a logo image at center of barcode.
// Tags: qr code, barcode generation, logo overlay, image output, aspose.barcode, aspose.drawing, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a QR code, draws a simple logo, and overlays the logo at the center of the QR code image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the QR code with a centered logo and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare the output directory where the final image will be saved.
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // --------------------------------------------------------------------
        // Define the data to encode in the QR code.
        // --------------------------------------------------------------------
        string qrText = "https://www.example.com";

        // --------------------------------------------------------------------
        // Create a QR code generator and configure its visual parameters.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, qrText))
        {
            // Set the size of a single QR module (pixel dimension).
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Generate the QR code as a bitmap image.
            using (var barcodeBmp = generator.GenerateBarCodeImage())
            {
                // ----------------------------------------------------------------
                // Create a simple logo bitmap (red square) that will be placed on the QR code.
                // ----------------------------------------------------------------
                using (var logoBmp = new Bitmap(100, 100))
                {
                    using (var logoGraphics = Graphics.FromImage(logoBmp))
                    {
                        // Fill the logo background with red.
                        logoGraphics.Clear(Color.Red);
                        // Optional: draw a simple "LOGO" text here.
                        // Font handling omitted for simplicity.
                    }

                    // ----------------------------------------------------------------
                    // Calculate the top-left coordinates to center the logo on the QR code.
                    // ----------------------------------------------------------------
                    int x = (barcodeBmp.Width - logoBmp.Width) / 2;
                    int y = (barcodeBmp.Height - logoBmp.Height) / 2;

                    // ----------------------------------------------------------------
                    // Overlay the logo onto the QR code bitmap.
                    // ----------------------------------------------------------------
                    using (var graphics = Graphics.FromImage(barcodeBmp))
                    {
                        graphics.DrawImage(logoBmp, x, y, logoBmp.Width, logoBmp.Height);
                    }

                    // ----------------------------------------------------------------
                    // Save the combined image to the output directory as a PNG file.
                    // ----------------------------------------------------------------
                    string finalPath = Path.Combine(outputDir, "qr_with_logo.png");
                    barcodeBmp.Save(finalPath, ImageFormat.Png);
                    Console.WriteLine($"QR code with logo saved to: {finalPath}");
                }
            }
        }
    }
}