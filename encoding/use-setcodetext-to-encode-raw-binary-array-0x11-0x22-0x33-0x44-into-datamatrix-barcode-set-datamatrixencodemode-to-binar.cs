using System;
using System.IO;
using Aspose.BarCode.Generation;

class Program
{
    static void Main()
    {
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrixBinary.png");
        byte[] rawData = new byte[] { 0x11, 0x22, 0x33, 0x44 };

        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            generator.SetCodeText(rawData);
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}