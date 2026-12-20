using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

class Program
{
    static void Main(string[] args)
    {
        string imagePath = args.Length > 0 ? args[0] : "barcode.png";
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return;
        }

        string outputPath = "output.txt";

        try
        {
            using (BarCodeReader read = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
            {
                read.QualitySettings.XDimension = XDimensionMode.Small;
                read.QualitySettings.BarcodeQuality = BarcodeQualityMode.High;

                BarCodeResult[] results = read.ReadBarCodes();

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
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}