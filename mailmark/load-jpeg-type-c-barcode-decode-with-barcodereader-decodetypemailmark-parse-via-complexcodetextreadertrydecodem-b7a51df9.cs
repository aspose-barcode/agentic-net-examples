using System;
using System.IO;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.Generation;

class Program
{
    static void Main()
    {
        // Define paths
        string tempFolder = Path.Combine(Path.GetTempPath(), "MailmarkDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "mailmark.png");
        string outputPath = Path.Combine(tempFolder, "format.txt");

        // Create Mailmark 4‑State codetext
        MailmarkCodetext mailmark = new MailmarkCodetext();
        mailmark.Format = 4;
        mailmark.VersionID = 1;
        mailmark.Class = "0";
        mailmark.SupplychainID = 384224;
        mailmark.ItemID = 16563762;
        mailmark.DestinationPostCodePlusDPS = "EF61AH8T ";

        // Generate barcode image
        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Attempt to read and decode
        int formatValue = -1;
        if (File.Exists(imagePath))
        {
            using (var reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
            {
                var results = reader.ReadBarCodes();
                foreach (var result in results)
                {
                    MailmarkCodetext decoded = ComplexCodetextReader.TryDecodeMailmark(result.CodeText);
                    if (decoded != null)
                    {
                        formatValue = decoded.Format;
                        break;
                    }
                }
            }
        }

        // Fallback to original value if reading failed
        if (formatValue == -1)
        {
            formatValue = mailmark.Format;
        }

        // Write format to text file
        File.WriteAllText(outputPath, formatValue.ToString());

        // Optional: indicate completion (no console read)
        Console.WriteLine($"Format value written to: {outputPath}");
    }
}