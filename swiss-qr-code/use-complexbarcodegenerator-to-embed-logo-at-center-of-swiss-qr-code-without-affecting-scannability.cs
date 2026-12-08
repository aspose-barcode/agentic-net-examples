// Title: Embedding a Logo into a Swiss QR Code using ComplexBarcodeGenerator
// Description: Demonstrates how to generate a Swiss QR Code with billing data and embed a custom logo at its center while preserving scan reliability.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of ComplexBarcodeGenerator together with SwissQRCodetext to create Swiss QR Codes, a common requirement in European payment processing. Developers often need to customize these codes—adding logos or branding—without compromising scannability. The snippet highlights key API classes (ComplexBarcodeGenerator, SwissQRCodetext, Bitmap, Graphics) and typical steps such as setting QR error correction, rendering the barcode, and compositing images.
// Prompt: Use ComplexBarcodeGenerator to embed a logo at the center of the Swiss QR Code without affecting scannability.
// Tags: swiss qr code, logo embedding, complexbarcodegenerator, barcode generation, png output, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates a Swiss QR Code containing billing information and embeds a simple logo at its center.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the QR code, adds a logo, and saves the result as a PNG file.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare output directory and file path
        // --------------------------------------------------------------------
        string outputDir = Directory.GetCurrentDirectory();
        string outputPath = Path.Combine(outputDir, "SwissQRWithLogo.png");

        // --------------------------------------------------------------------
        // Build Swiss QR Code payload (bill data)
        // --------------------------------------------------------------------
        var swissQr = new SwissQRCodetext();
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissQr.Bill.Creditor.Name = "John Doe";
        swissQr.Bill.Creditor.CountryCode = "CH";
        swissQr.Bill.Account = "CH9300762011623852957";
        swissQr.Bill.Amount = 199.95m;
        swissQr.Bill.Currency = "CHF";

        // --------------------------------------------------------------------
        // Configure generator: set module size and high error correction level
        // --------------------------------------------------------------------
        using (var generator = new ComplexBarcodeGenerator(swissQr))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;

            // ----------------------------------------------------------------
            // Render the QR code to a bitmap
            // ----------------------------------------------------------------
            using (Bitmap barcodeBmp = generator.GenerateBarCodeImage())
            {
                // ----------------------------------------------------------------
                // Create a simple logo bitmap (a red circle) to overlay
                // ----------------------------------------------------------------
                using (Bitmap logoBmp = new Bitmap(100, 100))
                {
                    using (Graphics gLogo = Graphics.FromImage(logoBmp))
                    {
                        gLogo.Clear(Color.Transparent);
                        using (Brush brush = new SolidBrush(Color.Red))
                        {
                            gLogo.FillEllipse(brush, 0, 0, 100, 100);
                        }
                    }

                    // ----------------------------------------------------------------
                    // Compute coordinates to center the logo on the QR code
                    // ----------------------------------------------------------------
                    int x = (barcodeBmp.Width - logoBmp.Width) / 2;
                    int y = (barcodeBmp.Height - logoBmp.Height) / 2;

                    // ----------------------------------------------------------------
                    // Draw the logo onto the QR code bitmap
                    // ----------------------------------------------------------------
                    using (Graphics gBarcode = Graphics.FromImage(barcodeBmp))
                    {
                        gBarcode.DrawImage(logoBmp, x, y, logoBmp.Width, logoBmp.Height);
                    }

                    // ----------------------------------------------------------------
                    // Save the combined image as PNG
                    // ----------------------------------------------------------------
                    barcodeBmp.Save(outputPath, ImageFormat.Png);
                }
            }
        }

        Console.WriteLine($"Swiss QR Code with embedded logo saved to: {outputPath}");
    }
}