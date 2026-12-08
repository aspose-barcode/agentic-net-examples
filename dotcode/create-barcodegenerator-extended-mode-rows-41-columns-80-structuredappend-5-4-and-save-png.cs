using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

class Program
{
    static void Main()
    {
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample Text"))
        {
            // Set Extended mode
            generator.Parameters.Barcode.Pdf417.EncodeMode = Pdf417EncodeMode.Extended;
            // Set rows and columns
            generator.Parameters.Barcode.Pdf417.Rows = 41;
            generator.Parameters.Barcode.Pdf417.Columns = 80;
            // Structured Append settings (using QR parameters)
            generator.Parameters.Barcode.QR.StructuredAppend.TotalCount = 5;
            generator.Parameters.Barcode.QR.StructuredAppend.SequenceIndicator = 4;
            generator.Parameters.Barcode.QR.StructuredAppend.ParityByte = 0;
            // Save as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}