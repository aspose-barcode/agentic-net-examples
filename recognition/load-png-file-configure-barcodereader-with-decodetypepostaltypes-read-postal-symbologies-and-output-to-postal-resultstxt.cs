using System;
using System.Collections.Generic;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

class Program
{
    static void Main(string[] args)
    {
        string imagePath = args.Length > 0 ? args[0] : "sample.png";

        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return;
        }

        BaseDecodeType decodeType = DecodeType.PostalTypes;
        var outputLines = new List<string>();

        using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
        {
            BarCodeResult[] results = reader.ReadBarCodes();
            foreach (BarCodeResult result in results)
            {
                string line = $"{result.CodeTypeName}:{result.CodeText}";
                outputLines.Add(line);
                Console.WriteLine(line);
            }
        }

        string outputPath = "postal_results.txt";
        File.WriteAllLines(outputPath, outputLines);
        Console.WriteLine($"Results written to {outputPath}");
    }
}