using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;

class Program
{
    static void Main()
    {
        string imagePath = "input.png";
        string outputPath = "gs1qr.txt";

        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        try
        {
            using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.GS1QR))
            {
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    foreach (var result in reader.ReadBarCodes())
                    {
                        writer.WriteLine(result.CodeText);
                    }
                }
            }

            Console.WriteLine($"Decoding completed. Results written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during processing: {ex.Message}");
        }
    }
}