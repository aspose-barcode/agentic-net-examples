using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

class Program
{
    static void Main()
    {
        string inputPath = "barcode.png";
        string outputPath = "output.txt";

        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
        {
            reader.QualitySettings.XDimension = XDimensionMode.Large;
            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low;

            BarCodeResult[] results = reader.ReadBarCodes();

            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }

            Console.WriteLine($"Read {results.Length} barcode(s). Results saved to {outputPath}.");
        }
    }
}