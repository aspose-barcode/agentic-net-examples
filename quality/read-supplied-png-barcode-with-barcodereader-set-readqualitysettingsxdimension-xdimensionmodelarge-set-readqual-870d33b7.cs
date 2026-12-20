using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

class Program
{
    static void Main()
    {
        string imagePath = "barcode.png";
        string outputPath = "output.txt";

        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Determine XDimension mode, fallback if "Large" is not defined
        XDimensionMode xDimMode;
        if (!Enum.TryParse<XDimensionMode>("Large", out xDimMode))
        {
            Console.WriteLine("XDimensionMode.Large is not available; using XDimensionMode.Normal as fallback.");
            xDimMode = XDimensionMode.Normal;
        }

        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            reader.QualitySettings.XDimension = xDimMode;
            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.High;

            BarCodeResult[] results = reader.ReadBarCodes();

            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                if (results.Length == 0)
                {
                    writer.WriteLine("No barcodes detected.");
                }
                else
                {
                    foreach (BarCodeResult result in results)
                    {
                        writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                    }
                }
            }
        }

        Console.WriteLine($"Reading completed. Results saved to {outputPath}");
    }
}