using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

class Program
{
    static void Main()
    {
        string imagePath = "Mailmark2D_Type29.png";
        string outputPath = "CustomerContent.txt";

        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        BaseDecodeType decodeType = DecodeType.DataMatrix;

        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            foreach (var result in reader.ReadBarCodes())
            {
                Mailmark2DCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmark != null)
                {
                    string content = mailmark.CustomerContent ?? string.Empty;
                    File.WriteAllText(outputPath, content);
                    Console.WriteLine($"CustomerContent written to {outputPath}");
                    break;
                }
            }
        }
    }
}