using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Prepare temporary file paths
        string tempDir = Path.Combine(Path.GetTempPath(), "Mailmark2D_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string pngPath = Path.Combine(tempDir, "mailmark2d_type29.png");
        string jsonPath = Path.Combine(tempDir, "mailmark2d_result.json");

        // Create Mailmark2D codetext with Type_29 and CustomerContent
        var mailmark2D = new Mailmark2DCodetext();
        mailmark2D.DataMatrixType = Mailmark2DType.Type_29;
        mailmark2D.CustomerContent = "CUSTOM DATA";

        // Generate barcode image and save as PNG
        using (var generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(pngPath, BarCodeImageFormat.Png);
        }

        // Decode the generated PNG using DataMatrix decode type
        using (var reader = new BarCodeReader(pngPath, DecodeType.DataMatrix))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Mailmark2DCodetext decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (decoded != null)
                {
                    string json = JsonSerializer.Serialize(decoded, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(jsonPath, json);
                    Console.WriteLine($"Decoded data saved to: {jsonPath}");
                }
                else
                {
                    Console.WriteLine("Failed to decode Mailmark2D codetext.");
                }
            }
        }
    }
}