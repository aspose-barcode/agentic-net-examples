using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeGammaDelta.png");
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.DotCode, "GammaDelta"))
        {
            gen.Parameters.Barcode.XDimension.Pixels = 10;
            gen.Parameters.Barcode.DotCode.Columns = 9;
            gen.Parameters.Barcode.DotCode.AspectRatio = 2.0f;
            gen.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Auto;
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}