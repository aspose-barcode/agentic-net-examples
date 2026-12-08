using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

class Program
{
    static void Main(string[] args)
    {
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DotCodeColumns11.png");
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.DotCode, "ColumnsOnly"))
        {
            gen.Parameters.Barcode.DotCode.Columns = 11;
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}