using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

class Program
{
    static void Main()
    {
        // Prepare output file path
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_auto_mode_rows7_structuredappend.png");

        // Create barcode generator for QR code with sample text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample Text"))
        {
            // Set EncodeMode to Auto
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Auto;

            // Set version corresponding to 7 rows (Version07)
            generator.Parameters.Barcode.QR.Version = QRVersion.Version07;

            // Configure Structured Append
            generator.Parameters.Barcode.QR.StructuredAppend.TotalCount = 5;
            generator.Parameters.Barcode.QR.StructuredAppend.SequenceIndicator = 2;
            generator.Parameters.Barcode.QR.StructuredAppend.ParityByte = 0;

            // Save as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}