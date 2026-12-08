using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

class Program
{
    static void Main()
    {
        // Define output file path
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrixBinary.png");

        // Create barcode generator for DataMatrix
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Raw binary data to encode
            byte[] rawData = new byte[] { 0x55, 0x66, 0x77, 0x88 };

            // Set code text using raw bytes
            generator.SetCodeText(rawData);

            // Set encode mode to Binary
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;

            // Save barcode as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}