using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

class Program
{
    static void Main()
    {
        // Create a unique temporary folder
        string tempFolder = Path.Combine(Path.GetTempPath(), "MailmarkExample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Paths for the generated barcode image and the output text file
        string barcodePath = Path.Combine(tempFolder, "Mailmark4State.png");
        string outputPath = Path.Combine(tempFolder, "ItemID.txt");

        // Generate a Mailmark Type L barcode
        MailmarkCodetext mailmarkCode = new MailmarkCodetext();
        mailmarkCode.Format = 4;                     // Type L format
        mailmarkCode.VersionID = 1;
        mailmarkCode.Class = "0";
        mailmarkCode.SupplychainID = 384224;
        mailmarkCode.ItemID = 16563762;
        mailmarkCode.DestinationPostCodePlusDPS = "EF61AH8T ";

        using (var generator = new ComplexBarcodeGenerator(mailmarkCode))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify the generated file exists
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to generate the barcode image.");
            return;
        }

        // Read and decode the Mailmark barcode
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Mailmark))
        {
            var results = reader.ReadBarCodes();
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected in the image.");
                return;
            }

            MailmarkCodetext decoded = ComplexCodetextReader.TryDecodeMailmark(results[0].CodeText);
            if (decoded == null)
            {
                Console.WriteLine("Failed to parse Mailmark codetext.");
                return;
            }

            // Extract ItemID and save to a text file
            string itemIdText = decoded.ItemID.ToString();
            File.WriteAllText(outputPath, itemIdText);
            Console.WriteLine($"ItemID ({itemIdText}) saved to: {outputPath}");
        }
    }
}