// Title: Generate Swiss QR Code with Custom DPI and Dimensions
// Description: Demonstrates creating a Swiss QR bill barcode using Aspose.BarCode, configuring a 300 dpi resolution and custom pixel dimensions, then saving it as a PNG image suitable for printing.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the ComplexBarcodeGenerator and SwissQRCodetext classes for producing structured QR codes such as Swiss QR bills. Typical use cases include generating high‑resolution printable barcodes for invoices, payment slips, and other financial documents where precise sizing and color control are required.
// Prompt: Configure ComplexBarcodeGenerator to produce a 300 dpi PNG image with custom dimensions for printing.
// Tags: swissqr, complexbarcode, resolution, dimensions, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Swiss QR bill barcode with custom resolution and image size using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures parameters, and saves the image.
    /// </summary>
    static void Main()
    {
        // Prepare Swiss QR codetext with creditor and payment details
        var swissQr = new SwissQRCodetext();
        swissQr.Bill.Creditor.Name = "John Doe";
        swissQr.Bill.Creditor.CountryCode = "CH";
        swissQr.Bill.Account = "CH9300762011623852957";
        swissQr.Bill.Amount = 199.95m;
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;

        // Generate complex barcode using the prepared codetext
        using (var generator = new ComplexBarcodeGenerator(swissQr))
        {
            // Set image resolution to 300 DPI for high‑quality printing
            generator.Parameters.Resolution = 300f;

            // Define custom image dimensions in pixels
            generator.Parameters.ImageWidth.Pixels = 1200f;
            generator.Parameters.ImageHeight.Pixels = 600f;

            // Set module (X) dimension to control barcode density
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure barcode and background colors
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;

            // Save the generated barcode as a PNG file
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "SwissQR.png");
            generator.Save(outputPath, BarCodeImageFormat.Png);
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
    }
}