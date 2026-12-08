using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = args.Length > 0 ? args[0] : "qr.png";
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"File not found: {inputPath}");
            return;
        }

        string outputPath = "ext69.txt";

        try
        {
            using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.QR))
            {
                reader.BarcodeSettings.DetectEncoding = true;
                BarCodeResult[] results = reader.ReadBarCodes();

                if (results != null && results.Length > 0)
                {
                    using (StreamWriter writer = new StreamWriter(outputPath, false))
                    {
                        foreach (BarCodeResult result in results)
                        {
                            writer.WriteLine(result.CodeText);
                        }
                    }
                    Console.WriteLine($"Decoded text written to {outputPath}");
                }
                else
                {
                    Console.WriteLine("No barcode detected.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}