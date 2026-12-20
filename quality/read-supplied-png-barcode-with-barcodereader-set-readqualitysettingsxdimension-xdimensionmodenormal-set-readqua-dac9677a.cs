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

        try
        {
            using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
            {
                reader.QualitySettings.XDimension = XDimensionMode.Normal;
                reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.Normal;

                BarCodeResult[] results = reader.ReadBarCodes();

                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    foreach (BarCodeResult result in results)
                    {
                        writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                    }
                }

                Console.WriteLine($"Decoded {results.Length} barcode(s). Results saved to {outputPath}.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during barcode reading: {ex.Message}");
        }
    }
}