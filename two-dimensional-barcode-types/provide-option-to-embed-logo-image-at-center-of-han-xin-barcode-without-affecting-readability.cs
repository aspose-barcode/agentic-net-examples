// Title: Embed a logo image at the center of a Han Xin barcode
// Description: Demonstrates how to generate a Han Xin barcode, overlay a custom logo bitmap at its center, and verify that the barcode remains readable.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator to create a Han Xin symbology barcode, Graphics to composite a logo image, and BarCodeReader to decode the result. Developers often need to brand barcodes with logos while preserving scanability, making this pattern useful for marketing and product labeling scenarios.
// Prompt: Provide option to embed logo image at center of Han Xin barcode without affecting readability.
// Tags: hanxin, logo, png, barcodegenerator, barcodereader, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates embedding a logo into a Han Xin barcode and verifying its readability.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a Han Xin barcode, adds a logo, saves the image, and decodes it.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary output directory
        string outputDir = Path.Combine(Path.GetTempPath(), "HanXinLogoDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Create a simple logo bitmap (red circle on white background)
        using (var logoBmp = new Bitmap(50, 50))
        {
            using (var gLogo = Graphics.FromImage(logoBmp))
            {
                // Fill background with white
                gLogo.Clear(Color.White);
                // Draw a red circle as the logo
                using (var brush = new SolidBrush(Color.Red))
                {
                    gLogo.FillEllipse(brush, 5, 5, 40, 40);
                }
            }

            // Generate Han Xin barcode with sample text
            using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, "Sample123"))
            {
                // Optional: configure encoding mode or error correction level
                // generator.Parameters.Barcode.HanXin.HanXinEncodeMode = HanXinEncodeMode.Auto;
                // generator.Parameters.Barcode.HanXin.ErrorLevel = HanXinErrorLevel.L2;

                using (var barcodeBmp = generator.GenerateBarCodeImage())
                {
                    // Calculate position to center the logo on the barcode
                    int x = (barcodeBmp.Width - logoBmp.Width) / 2;
                    int y = (barcodeBmp.Height - logoBmp.Height) / 2;

                    // Composite the logo onto the barcode image
                    using (var gBar = Graphics.FromImage(barcodeBmp))
                    {
                        gBar.DrawImage(logoBmp, x, y, logoBmp.Width, logoBmp.Height);
                    }

                    // Save the final image as PNG
                    string finalPath = Path.Combine(outputDir, "HanXinWithLogo.png");
                    barcodeBmp.Save(finalPath, ImageFormat.Png);
                    Console.WriteLine($"Barcode with logo saved to: {finalPath}");

                    // Verify readability by decoding the barcode from the generated image
                    BaseDecodeType decodeType = DecodeType.HanXin;
                    using (var reader = new BarCodeReader(barcodeBmp, decodeType))
                    {
                        var results = reader.ReadBarCodes();
                        if (results != null && results.Length > 0)
                        {
                            Console.WriteLine($"Decoded text: {results[0].CodeText}");
                        }
                        else
                        {
                            Console.WriteLine("No barcode detected.");
                        }
                    }
                }
            }
        }
    }
}