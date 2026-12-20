// Title: Composite barcode image with QR, Code128, and Australian Post saved as GIF
// Description: Demonstrates generating three different barcodes, positioning them on a bitmap canvas using absolute coordinates, and saving the result as a GIF image.
// Category-Description: This example belongs to the Aspose.BarCode image composition category. It shows how to use BarcodeGenerator to create QR, Code128, and postal barcodes, render them to Bitmap objects, combine them with Aspose.Drawing graphics, and export to common image formats. Developers working with multi‑barcode layouts, labels, or composite graphics can use these APIs to place barcodes precisely on a canvas.
// Prompt: Generate a composite image with QR Code, Code 128, and postal barcodes positioned using absolute coordinates and save as GIF. Use a compatible local bitmap-composition backend.
// Tags: qr code, code128, australia post, composite image, gif, barcode generation, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates QR, Code128, and Australian Post barcodes,
/// draws them onto a single bitmap at specified coordinates, and saves the
/// composite image as a GIF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates individual barcodes,
    /// composes them on a canvas, and writes the result to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the composite GIF image.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CompositeBarcode.gif");

        // Create a QR Code generator with sample data.
        using (var qrGen = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Code"))
        {
            qrGen.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            qrGen.Parameters.BackColor = Aspose.Drawing.Color.White;
            qrGen.Parameters.Barcode.XDimension.Point = 2f;

            // Create a Code128 generator with sample data.
            using (var code128Gen = new BarcodeGenerator(EncodeTypes.Code128, "CODE128"))
            {
                code128Gen.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
                code128Gen.Parameters.BackColor = Aspose.Drawing.Color.White;
                code128Gen.Parameters.Barcode.XDimension.Point = 2f;

                // Create an Australian Post (postal) barcode generator with sample data.
                using (var postalGen = new BarcodeGenerator(EncodeTypes.AustraliaPost, "1100000000"))
                {
                    postalGen.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
                    postalGen.Parameters.BackColor = Aspose.Drawing.Color.White;
                    postalGen.Parameters.Barcode.XDimension.Point = 2f;
                    // Set a short bar height for better visibility of the postal barcode.
                    postalGen.Parameters.Barcode.Postal.ShortBarHeight.Point = 5f;

                    // Generate bitmap images for each barcode.
                    using (Bitmap qrBmp = qrGen.GenerateBarCodeImage())
                    using (Bitmap code128Bmp = code128Gen.GenerateBarCodeImage())
                    using (Bitmap postalBmp = postalGen.GenerateBarCodeImage())
                    {
                        // Define canvas dimensions large enough to contain all barcodes.
                        int canvasWidth = 800;
                        int canvasHeight = 600;

                        // Create a blank canvas bitmap and obtain a graphics object for drawing.
                        using (Bitmap canvas = new Bitmap(canvasWidth, canvasHeight))
                        using (Graphics graphics = Graphics.FromImage(canvas))
                        {
                            // Fill the canvas background with white.
                            graphics.Clear(Aspose.Drawing.Color.White);

                            // Draw the QR Code at absolute position (50, 50).
                            graphics.DrawImage(qrBmp, 50, 50);

                            // Draw the Code128 barcode at absolute position (400, 50).
                            graphics.DrawImage(code128Bmp, 400, 50);

                            // Draw the Australian Post barcode at absolute position (200, 300).
                            graphics.DrawImage(postalBmp, 200, 300);

                            // Save the composed image as a GIF file.
                            using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                            {
                                canvas.Save(fs, ImageFormat.Gif);
                            }
                        }
                    }
                }
            }
        }

        // Inform the user where the composite image has been saved.
        Console.WriteLine($"Composite barcode image saved to: {outputPath}");
    }
}