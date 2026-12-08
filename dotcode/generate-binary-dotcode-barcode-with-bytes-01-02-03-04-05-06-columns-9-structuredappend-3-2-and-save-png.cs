using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

class Program
{
    static void Main()
    {
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "dotcode_binary.png");
        byte[] data = { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06 };

        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode))
        {
            generator.SetCodeText(data);
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary;
            generator.Parameters.Barcode.DotCode.Columns = 9;
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 3;
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 2;

            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Binary DotCode barcode saved to: {outputPath}");
    }
}