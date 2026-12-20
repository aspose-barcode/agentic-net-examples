using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

class Program
{
    static void Main()
    {
        string imagePath = "Mailmark4State.png";
        string outputPath = "MailmarkFormat.txt";

        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        using (var reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            BarCodeResult[] results = reader.ReadBarCodes();
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcode recognized.");
                return;
            }

            MailmarkCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark(results[0].CodeText);
            if (mailmark == null)
            {
                Console.WriteLine("Failed to decode Mailmark codetext.");
                return;
            }

            string formatText = $"Format: {mailmark.Format}";
            File.WriteAllText(outputPath, formatText);
            Console.WriteLine($"Format written to {outputPath}");
        }
    }
}