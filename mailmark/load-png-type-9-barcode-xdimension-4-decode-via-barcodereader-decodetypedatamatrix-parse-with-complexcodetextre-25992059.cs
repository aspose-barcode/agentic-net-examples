using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

class Program
{
    static void Main()
    {
        // Define file paths
        string imagePath = "Mailmark2D_Type9.png";
        string outputPath = "ItemID.txt";

        // Create Mailmark 2D codetext
        var mailmark2d = new Mailmark2DCodetext
        {
            InformationTypeID = "0",
            VersionID = "1",
            Class = "1",
            RTSFlag = "0",
            SupplyChainID = 384224,
            ItemID = 16563762,
            DestinationPostCodeAndDPS = "EF61AH8T ",
            CustomerContent = "CUST01",
            CustomerContentEncodeMode = DataMatrixEncodeMode.C40,
            DataMatrixType = Mailmark2DType.Type_9
        };

        // Generate the barcode image
        using (var generator = new ComplexBarcodeGenerator(mailmark2d))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Read and decode the barcode
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            foreach (var result in reader.ReadBarCodes())
            {
                var decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (decoded != null)
                {
                    string itemIdText = decoded.ItemID.ToString();
                    File.WriteAllText(outputPath, itemIdText);
                    Console.WriteLine($"ItemID extracted and saved: {itemIdText}");
                }
            }
        }
    }
}