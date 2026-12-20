using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

class Program
{
    static void Main()
    {
        string inputPath = "mailmark2d_type7.tif";
        string outputPath = "mailmark2d_output.json";

        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        var decodedList = new List<Mailmark2DCodetext>();

        try
        {
            using (var reader = new BarCodeReader(inputPath, DecodeType.DataMatrix))
            {
                foreach (var result in reader.ReadBarCodes())
                {
                    var mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                    if (mailmark != null)
                    {
                        decodedList.Add(mailmark);
                    }
                }
            }

            string json = JsonSerializer.Serialize(decodedList, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputPath, json);
            Console.WriteLine($"Decoded data saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}