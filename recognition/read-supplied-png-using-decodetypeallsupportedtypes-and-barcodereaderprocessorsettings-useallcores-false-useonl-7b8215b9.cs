using System;
using System.Collections.Generic;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

class Program
{
    static void Main()
    {
        string inputPath = "sample.png";
        string outputPath = "decoded.txt";

        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Configure multithreaded processing settings
        BarCodeReader.ProcessorSettings.UseAllCores = false;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 2;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 5;

        using (var reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
        {
            BarCodeResult[] results = reader.ReadBarCodes();

            var lines = new List<string>();
            foreach (var result in results)
            {
                if (!string.IsNullOrEmpty(result.CodeText))
                {
                    lines.Add(result.CodeText);
                }
            }

            try
            {
                File.WriteAllLines(outputPath, lines);
                Console.WriteLine($"Decoded text saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write output file: {ex.Message}");
            }
        }
    }
}