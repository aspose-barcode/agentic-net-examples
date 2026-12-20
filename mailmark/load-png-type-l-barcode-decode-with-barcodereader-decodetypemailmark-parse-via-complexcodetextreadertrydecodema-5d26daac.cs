using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

class Program
{
    static void Main()
    {
        // Create a unique temporary folder
        string tempFolder = Path.Combine(Path.GetTempPath(), "MailmarkDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        string imagePath = Path.Combine(tempFolder, "MailmarkL.png");
        string outputTextPath = Path.Combine(tempFolder, "Format.txt");

        // Generate a Mailmark Type L barcode
        MailmarkCodetext mailmark = new MailmarkCodetext();
        mailmark.Format = 4;
        mailmark.VersionID = 1;
        mailmark.Class = "0";
        mailmark.SupplychainID = 384224;
        mailmark.ItemID = 16563762;
        mailmark.DestinationPostCodePlusDPS = "EF61AH8T ";

        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.BarHeight.Pixels = 50;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify the image was created
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create the barcode image.");
            return;
        }

        // Read and decode the Mailmark barcode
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
            MailmarkCodetext decoded = ComplexCodetextReader.TryDecodeMailmark(codeText);
            if (decoded == null)
            {
                Console.WriteLine("Failed to parse Mailmark codetext.");
                return;
            }

            // Extract the Format property and write to a text file
            string formatValue = decoded.Format.ToString();
            File.WriteAllText(outputTextPath, formatValue);
            Console.WriteLine($"Format value ({formatValue}) written to: {outputTextPath}");
        }
    }
}