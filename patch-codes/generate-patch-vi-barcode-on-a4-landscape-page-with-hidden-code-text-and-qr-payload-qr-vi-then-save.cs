using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "PatchCodeVI.png");
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch VI"))
        {
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.A4_LANDSCAPE;
            generator.Parameters.Barcode.PatchCode.ExtraBarcodeText = "QR_VI";
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }
        Console.WriteLine($"Patch VI barcode saved to {outputPath}");
    }
}