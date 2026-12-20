using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

class Program
{
    static void Main(string[] args)
    {
        string imagePath = "barcode.png";
        string outputPath = "output.txt";

        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        var sb = new StringBuilder();

        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            reader.QualitySettings.MinimalXDimension = 3f;

            BarCodeResult[] results = reader.ReadBarCodes();
            foreach (var result in results)
            {
                sb.AppendLine($"{result.CodeTypeName}:{result.CodeText}");
            }
        }

        File.WriteAllText(outputPath, sb.ToString());
        Console.WriteLine($"Results written to {outputPath}");
    }
}