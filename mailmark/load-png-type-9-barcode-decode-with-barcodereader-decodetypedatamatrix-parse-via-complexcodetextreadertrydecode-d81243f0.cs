using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

class Program
{
    static void Main()
    {
        string imagePath = "Mailmark2DType9.png";
        string outputPath = "CustomerContent.txt";

        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            foreach (var result in reader.ReadBarCodes())
            {
                var mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmark == null)
                {
                    continue;
                }

                string content = mailmark.CustomerContent ?? string.Empty;

                using (var writer = new StreamWriter(outputPath, false))
                {
                    writer.WriteLine(content);
                }

                Console.WriteLine($"CustomerContent extracted and written to {outputPath}");
                // Assuming only one barcode is needed; break after first successful extraction.
                break;
            }
        }
    }
}