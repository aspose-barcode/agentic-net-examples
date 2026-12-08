// Title: Swiss Post Parcel Additional Service Barcode with Embedded QR Code
// Description: Creates a Swiss Post Parcel additional service barcode (code 0327) and combines it with a QR code containing supplementary data, saving the result as a PNG image.
// Category-Description: This example demonstrates how to use Aspose.BarCode to generate different symbologies, specifically Swiss Post Parcel and QR codes, and how to combine generated images using Aspose.Drawing. Typical scenarios include packaging labels, logistics, and document automation where multiple barcodes must be presented together. Developers often work with BarcodeGenerator, EncodeTypes, and image manipulation classes to produce composite barcode graphics.
// Prompt: Generate a Swiss Post Parcel additional service code barcode with embedded QR code for supplementary data.
// Tags: barcode, swisspost, qr, image, generation, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generation of a Swiss Post Parcel additional service barcode
/// and a QR code, then combines them into a single PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcodes, merges them, and saves the result.
    /// </summary>
    static void Main()
    {
        // Prepare output directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDir);

        // Generate Swiss Post Parcel Additional Service barcode (code 0327)
        using (var swissGen = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "0327"))
        {
            // Configure visual appearance of the Swiss Post barcode
            swissGen.Parameters.Barcode.XDimension.Pixels = 2;
            swissGen.Parameters.Barcode.BarHeight.Pixels = 40;
            swissGen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;
            swissGen.Parameters.CaptionAbove.Visible = true;
            swissGen.Parameters.CaptionAbove.Alignment = TextAlignment.Left;
            swissGen.Parameters.CaptionAbove.Text = "AR";
            swissGen.Parameters.CaptionAbove.Font.Size.Pixels = 24;
            swissGen.Parameters.CaptionAbove.Font.Style = FontStyle.Bold;

            // Render Swiss Post barcode to a bitmap
            using (Bitmap swissBmp = swissGen.GenerateBarCodeImage())
            {
                // Generate QR code containing supplementary data
                using (var qrGen = new BarcodeGenerator(EncodeTypes.QR, "Supplementary data"))
                {
                    // Configure QR code appearance and error correction level
                    qrGen.Parameters.Barcode.XDimension.Pixels = 2;
                    qrGen.Parameters.Barcode.BarHeight.Pixels = 40;
                    qrGen.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;

                    // Render QR code to a bitmap
                    using (Bitmap qrBmp = qrGen.GenerateBarCodeImage())
                    {
                        // Combine both images side by side with a margin
                        int margin = 10;
                        int combinedWidth = swissBmp.Width + qrBmp.Width + margin;
                        int combinedHeight = Math.Max(swissBmp.Height, qrBmp.Height);

                        using (Bitmap combined = new Bitmap(combinedWidth, combinedHeight))
                        {
                            using (Graphics g = Graphics.FromImage(combined))
                            {
                                // Fill background with white
                                g.Clear(Color.White);
                                // Draw Swiss Post barcode on the left
                                g.DrawImage(swissBmp, 0, 0);
                                // Draw QR code on the right, offset by margin
                                g.DrawImage(qrBmp, swissBmp.Width + margin, 0);
                            }

                            // Save the combined image as PNG
                            string outputPath = Path.Combine(outputDir, "SwissPostAdditionalServiceWithQR.png");
                            combined.Save(outputPath, ImageFormat.Png);
                            Console.WriteLine($"Combined barcode saved to: {outputPath}");
                        }
                    }
                }
            }
        }
    }
}