using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

class Program
{
    static void Main(string[] args)
    {
        string imagePath = "Mailmark2DType29.jpg";
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        string outputPath = "CustomerContent.txt";

        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            foreach (var result in reader.ReadBarCodes())
            {
                var mailmark = Aspose.BarCode.ComplexBarcode.ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmark != null)
                {
                    string content = mailmark.CustomerContent ?? string.Empty;
                    File.WriteAllText(outputPath, content);
                    Console.WriteLine($"CustomerContent extracted and written to {outputPath}");
                    break;
                }
            }
        }
    }
}