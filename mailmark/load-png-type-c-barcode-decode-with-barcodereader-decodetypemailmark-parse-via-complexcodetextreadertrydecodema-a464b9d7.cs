using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

class Program
{
    static void Main()
    {
        string imagePath = "mailmark.png";
        string outputPath = "ItemID.txt";

        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        BaseDecodeType decodeType = DecodeType.Mailmark;

        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            BarCodeResult[] results = reader.ReadBarCodes();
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

            int itemId = mailmark.ItemID;
            File.WriteAllText(outputPath, itemId.ToString());
            Console.WriteLine($"ItemID {itemId} saved to {outputPath}");
        }
    }
}