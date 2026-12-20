using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

class Program
{
    static void Main()
    {
        string imagePath = "Mailmark2DType9.png";
        string jsonPath = "Mailmark2D.json";

        if (!File.Exists(imagePath))
        {
            var mailmark2D = new Mailmark2DCodetext
            {
                DataMatrixType = Mailmark2DType.Type_9,
                CustomerContent = "CUSTOM DATA"
            };
            using (var generator = new ComplexBarcodeGenerator(mailmark2D))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        var results = new List<object>();
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            foreach (var result in reader.ReadBarCodes())
            {
                var mailmarkResult = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmarkResult != null)
                {
                    var obj = new
                    {
                        mailmarkResult.UPUCountryID,
                        mailmarkResult.InformationTypeID,
                        mailmarkResult.VersionID,
                        mailmarkResult.Class,
                        mailmarkResult.SupplyChainID,
                        mailmarkResult.ItemID,
                        mailmarkResult.DestinationPostCodeAndDPS,
                        mailmarkResult.RTSFlag,
                        mailmarkResult.ReturnToSenderPostCode,
                        mailmarkResult.CustomerContent
                    };
                    results.Add(obj);
                }
            }
        }

        string json = JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(jsonPath, json);
        Console.WriteLine($"JSON saved to {jsonPath}");
    }
}