using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

class Program
{
    static void Main(string[] args)
    {
        string imagePath = "Mailmark4State.png";
        string outputPath = "MailmarkFormat.txt";

        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        BaseDecodeType decodeType = DecodeType.Mailmark;

        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            var results = reader.ReadBarCodes();
            if (results.Length == 0)
            {
                Console.WriteLine("No Mailmark barcode detected.");
                return;
            }

            string codeText = results[0].CodeText;
            MailmarkCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark(codeText);
            if (mailmark == null)
            {
                Console.WriteLine("Failed to parse Mailmark codetext.");
                return;
            }

            string formatValue = mailmark.Format.ToString();
            File.WriteAllText(outputPath, formatValue);
            Console.WriteLine($"Mailmark Format value written to {outputPath}");
        }
    }
}