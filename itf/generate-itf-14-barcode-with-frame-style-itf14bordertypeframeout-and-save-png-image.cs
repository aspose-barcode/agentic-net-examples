using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF14_FrameOut.png");
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.FrameOut;
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }
        Console.WriteLine($"ITF‑14 barcode saved to: {outputPath}");
    }
}