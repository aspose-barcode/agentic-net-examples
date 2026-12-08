using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

class Program
{
    static void Main()
    {
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1_datamatrix.png");
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, "(01)32132132132133"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 3;
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}