using System;
using System.IO;
using System.Text;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "mailmark_type29.png";
        string outputPath = "CustomerContent.txt";

        if (!File.Exists(inputPath))
        {
            var mailmark2D = new Mailmark2DCodetext();
            mailmark2D.DataMatrixType = Mailmark2DType.Type_29;
            mailmark2D.CustomerContent = "CUSTOM";

            using (var generator = new ComplexBarcodeGenerator(mailmark2D))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Save(inputPath, BarCodeImageFormat.Png);
            }
        }

        var sb = new StringBuilder();

        using (var reader = new BarCodeReader(inputPath, DecodeType.DataMatrix))
        {
            foreach (var result in reader.ReadBarCodes())
            {
                var mailmarkResult = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmarkResult != null && !string.IsNullOrEmpty(mailmarkResult.CustomerContent))
                {
                    sb.AppendLine(mailmarkResult.CustomerContent);
                }
            }
        }

        File.WriteAllText(outputPath, sb.ToString());
    }
}