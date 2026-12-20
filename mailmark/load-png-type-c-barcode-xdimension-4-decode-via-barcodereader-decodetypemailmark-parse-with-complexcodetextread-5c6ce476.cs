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
        string tempDir = Path.Combine(Path.GetTempPath(), "MailmarkDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        string imagePath = Path.Combine(tempDir, "mailmark.png");
        string outputPath = Path.Combine(tempDir, "ItemID.txt");

        // Generate a Mailmark 4-state Type C barcode with XDimension = 4 pixels
        var mailmark = new MailmarkCodetext
        {
            Format = 4,                     // Type C
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(imagePath);
        }

        // Verify the image was created
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to generate the barcode image.");
            return;
        }

        // Read and decode the Mailmark barcode
        using (var reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            var results = reader.ReadBarCodes();
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcode detected in the image.");
                return;
            }

            foreach (var result in results)
            {
                var mailmarkResult = ComplexCodetextReader.TryDecodeMailmark(result.CodeText);
                if (mailmarkResult == null)
                {
                    Console.WriteLine("Failed to parse Mailmark codetext.");
                    continue;
                }

                string itemIdText = mailmarkResult.ItemID.ToString();
                File.WriteAllText(outputPath, itemIdText);
                Console.WriteLine($"ItemID extracted and saved to '{outputPath}': {itemIdText}");
            }
        }
    }
}