// Title: Generate QR Code with Maximum Error Correction and Mailmark Barcode using Aspose.BarCode
// Description: Demonstrates how to create a QR code with the highest Reed‑Solomon error correction level and a Mailmark 4‑State barcode using Aspose.BarCode's generation APIs.
// Category-Description: This example belongs to the barcode generation category of Aspose.BarCode, showcasing the use of BarcodeGenerator for standard symbologies (QR) and ComplexBarcodeGenerator for specialized formats (Mailmark). Developers often need to produce high‑reliability QR codes for low‑quality printing and generate industry‑specific barcodes such as Mailmark for postal services. The code illustrates setting QR error correction, configuring Mailmark parameters, and saving images in PNG format.
// Prompt: Set ComplexBarcodeGenerator ErrorCorrectionLevel to maximum to boost Reed‑Solomon redundancy for low‑quality prints.
// Tags: qr,mailmark,complexbarcode,generation,error-correction,barcode,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates barcode generation using Aspose.BarCode: a QR code with maximum error correction and a Mailmark 4‑State barcode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcodes, saves them to a temporary folder, and writes the file paths to the console.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary output directory
        string outputDir = Path.Combine(Path.GetTempPath(), "ComplexBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Generate QR Code with maximum error correction (Level H)
        using (var qrGenerator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR with max EC"))
        {
            // Set Reed‑Solomon error correction to the highest level
            qrGenerator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;
            string qrPath = Path.Combine(outputDir, "qr_max_ec.png");
            qrGenerator.Save(qrPath, BarCodeImageFormat.Png);
            Console.WriteLine($"QR barcode saved to: {qrPath}");
        }

        // Prepare Mailmark 4‑State barcode data (no adjustable error correction)
        var mailmark = new MailmarkCodetext
        {
            Format = 4,
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // Generate Mailmark barcode using ComplexBarcodeGenerator
        using (var complexGenerator = new ComplexBarcodeGenerator(mailmark))
        {
            string mailmarkPath = Path.Combine(outputDir, "mailmark.png");
            complexGenerator.Save(mailmarkPath, BarCodeImageFormat.Png);
            Console.WriteLine($"Mailmark barcode saved to: {mailmarkPath}");
        }

        Console.WriteLine("Barcode generation completed.");
    }
}