// Title: Combine QR, MSI, and Code 39 barcodes into a single PNG image
// Description: Generates three different barcodes (QR, MSI, Code 39), arranges them vertically, and saves the result as a PNG file.
// Category-Description: This example demonstrates Aspose.BarCode barcode generation combined with Aspose.Drawing bitmap composition. It shows how to create multiple barcode symbologies, calculate layout dimensions, and render them onto a single image—common tasks when building composite barcode graphics for packaging, labeling, or documentation. Key API classes include BarcodeGenerator, EncodeTypes, Bitmap, Graphics, and ImageFormat.
// Prompt: Create an image with QR Code, MSI, and Code 39 barcodes at top, middle, and bottom sections and save PNG. Use a compatible local bitmap-composition backend.
// Tags: qr, msi, code39, barcode generation, image composition, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates how to generate QR, MSI, and Code 39 barcodes,
/// combine them into a single image, and save the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates individual barcodes,
    /// composes them vertically, and writes the combined image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the combined PNG image.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CombinedBarcodes.png");

        // Create a QR Code barcode generator.
        using (var qrGenerator = new BarcodeGenerator(EncodeTypes.QR, "QR Example"))
        {
            // Set QR specific parameters.
            qrGenerator.Parameters.Barcode.XDimension.Pixels = 4;
            qrGenerator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

            // Generate the QR Code bitmap.
            using (Bitmap qrBitmap = qrGenerator.GenerateBarCodeImage())
            // Create an MSI barcode generator.
            using (var msiGenerator = new BarcodeGenerator(EncodeTypes.MSI, "123456"))
            {
                // Set MSI specific parameters.
                msiGenerator.Parameters.Barcode.XDimension.Pixels = 4;

                // Generate the MSI bitmap.
                using (Bitmap msiBitmap = msiGenerator.GenerateBarCodeImage())
                // Create a Code 39 barcode generator.
                using (var code39Generator = new BarcodeGenerator(EncodeTypes.Code39, "CODE39"))
                {
                    // Set Code 39 specific parameters.
                    code39Generator.Parameters.Barcode.XDimension.Pixels = 4;

                    // Generate the Code 39 bitmap.
                    using (Bitmap code39Bitmap = code39Generator.GenerateBarCodeImage())
                    {
                        // Calculate combined image dimensions with spacing between barcodes.
                        int spacing = 10;
                        int maxWidth = Math.Max(qrBitmap.Width, Math.Max(msiBitmap.Width, code39Bitmap.Width));
                        int totalHeight = qrBitmap.Height + spacing + msiBitmap.Height + spacing + code39Bitmap.Height;

                        // Create a blank bitmap to hold the combined image.
                        using (Bitmap combinedBitmap = new Bitmap(maxWidth, totalHeight))
                        {
                            // Obtain a graphics object for drawing onto the combined bitmap.
                            using (Graphics graphics = Graphics.FromImage(combinedBitmap))
                            {
                                // Fill the background with white.
                                graphics.Clear(Color.White);

                                int currentY = 0;

                                // Draw QR Code centered horizontally.
                                int qrX = (maxWidth - qrBitmap.Width) / 2;
                                graphics.DrawImage(qrBitmap, new Point(qrX, currentY));
                                currentY += qrBitmap.Height + spacing;

                                // Draw MSI barcode centered horizontally.
                                int msiX = (maxWidth - msiBitmap.Width) / 2;
                                graphics.DrawImage(msiBitmap, new Point(msiX, currentY));
                                currentY += msiBitmap.Height + spacing;

                                // Draw Code 39 barcode centered horizontally.
                                int code39X = (maxWidth - code39Bitmap.Width) / 2;
                                graphics.DrawImage(code39Bitmap, new Point(code39X, currentY));
                            }

                            // Save the combined bitmap as a PNG file.
                            using (FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                            {
                                combinedBitmap.Save(fileStream, ImageFormat.Png);
                            }
                        }
                    }
                }
            }
        }

        // Inform the user where the image was saved.
        Console.WriteLine($"Combined barcode image saved to: {outputPath}");
    }
}