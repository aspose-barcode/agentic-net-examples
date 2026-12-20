using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

class Program
{
    static void Main()
    {
        string inputPath = "mailmark_typeL.tif";
        string outputPath = "mailmark_format.txt";

        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        BaseDecodeType decodeType = DecodeType.Mailmark;

        using (var reader = new BarCodeReader(inputPath, decodeType))
        {
            BarCodeResult[] results = reader.ReadBarCodes();
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcode detected in the image.");
                return;
            }

            string codeText = results[0].CodeText;
            if (string.IsNullOrEmpty(codeText))
            {
                Console.WriteLine("Detected barcode has empty CodeText.");
                return;
            }

            MailmarkCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark(codeText);
            if (mailmark == null)
            {
                Console.WriteLine("Failed to decode Mailmark codetext.");
                return;
            }

            string formatValue = mailmark.Format.ToString();
            File.WriteAllText(outputPath, formatValue);
            Console.WriteLine($"Mailmark Format value ({formatValue}) written to {outputPath}");
        }
    }
}