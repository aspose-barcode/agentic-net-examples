using System;
using System.IO;
using System.Collections.Generic;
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
            File.WriteAllText(outputPath, "Input file not found.");
            return;
        }

        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
        {
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            reader.QualitySettings.MinimalXDimension = 4f;

            BarCodeResult[] results = reader.ReadBarCodes();

            List<string> lines = new List<string>();
            if (results != null && results.Length > 0)
            {
                foreach (BarCodeResult result in results)
                {
                    lines.Add($"{result.CodeTypeName}:{result.CodeText}");
                }
            }
            else
            {
                lines.Add("No barcodes detected.");
            }

            File.WriteAllLines(outputPath, lines);
        }
    }
}