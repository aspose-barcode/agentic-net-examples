// Title: Compose Code128 barcode with embedded logo saved as BMP
// Description: Demonstrates generating a Code128 barcode, drawing a custom logo, and saving the combined image as a BMP file.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating how to use BarcodeGenerator, Graphics, and Bitmap classes to create barcodes, overlay custom graphics, and export to bitmap formats. Developers often need to embed logos or other branding into barcodes for product packaging or inventory labels, and this snippet shows the typical workflow with Aspose.BarCode and Aspose.Drawing APIs.
// Prompt: Compose a local logo in the reserved text area of a Code128 barcode bitmap using a compatible graphics backend and save it as BMP.
// Tags: code128, barcode, logo, bmp, image generation, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

namespace BarcodeWithLogoExample
{
    /// <summary>
    /// Generates a Code128 barcode, draws a simple logo, merges them, and saves the result as a BMP image.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point of the example. Creates the barcode, adds a logo, and writes the output file.
        /// </summary>
        static void Main(string[] args)
        {
            // Define the output file path in the current working directory.
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode_with_logo.bmp");

            // Initialize the barcode generator for Code128 with the desired data.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
            {
                // Generate the barcode image as a bitmap.
                using (var barcodeBmp = generator.GenerateBarCodeImage())
                {
                    // Create a simple logo bitmap (red ellipse with "LOGO" text).
                    int logoWidth = 50;
                    int logoHeight = 20;
                    using (var logoBmp = new Bitmap(logoWidth, logoHeight))
                    {
                        // Draw the logo graphics.
                        using (var gLogo = Graphics.FromImage(logoBmp))
                        {
                            // Fill background with white.
                            gLogo.Clear(Color.White);
                            // Draw a red ellipse.
                            using (var brush = new SolidBrush(Color.Red))
                            {
                                gLogo.FillEllipse(brush, 0, 0, logoWidth, logoHeight);
                            }
                            // Render the "LOGO" text in black.
                            using (var font = new Font("Arial", 8f))
                            {
                                gLogo.DrawString("LOGO", font, new SolidBrush(Color.Black), new PointF(5f, 5f));
                            }
                        }

                        // Calculate position to place the logo near the bottom center of the barcode.
                        int x = (barcodeBmp.Width - logoBmp.Width) / 2;
                        int y = barcodeBmp.Height - logoBmp.Height - 10; // 10 pixels above the bottom edge

                        // Draw the logo onto the barcode image.
                        using (var gBar = Graphics.FromImage(barcodeBmp))
                        {
                            gBar.DrawImage(logoBmp, x, y, logoBmp.Width, logoBmp.Height);
                        }

                        // Save the combined image as a BMP file.
                        barcodeBmp.Save(outputPath, ImageFormat.Bmp);
                    }
                }
            }

            // Inform the user where the file was saved.
            Console.WriteLine($"Barcode with logo saved to: {outputPath}");
        }
    }
}