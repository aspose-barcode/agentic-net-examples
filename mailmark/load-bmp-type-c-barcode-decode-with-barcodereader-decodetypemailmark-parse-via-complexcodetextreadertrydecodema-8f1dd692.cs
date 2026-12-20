using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

class Program
{
    static void Main()
    {
        string inputPath = "mailmark.bmp";
        string outputPath = "ItemID.txt";

        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        var itemIds = new System.Collections.Generic.List<string>();

        using (var reader = new BarCodeReader(inputPath, DecodeType.Mailmark))
        {
            BarCodeResult[] results = reader.ReadBarCodes();
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcodes detected.");
            }
            else
            {
                foreach (var result in results)
                {
                    if (string.IsNullOrEmpty(result.CodeText))
                        continue;

                    MailmarkCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark(result.CodeText);
                    if (mailmark == null)
                        continue;

                    // ItemID may be numeric; convert to string for output
                    itemIds.Add(mailmark.ItemID.ToString());
                }
            }
        }

        if (itemIds.Count == 0)
        {
            Console.WriteLine("No Mailmark ItemID extracted.");
            return;
        }

        try
        {
            File.WriteAllLines(outputPath, itemIds);
            Console.WriteLine($"ItemID(s) saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}