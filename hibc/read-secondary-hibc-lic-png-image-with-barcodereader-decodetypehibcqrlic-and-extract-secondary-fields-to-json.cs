using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

class Program
{
    static void Main()
    {
        // Create a temporary folder for the sample barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "HIBCLICSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "HIBCLICSecondary.png");

        // Generate a HIBC LIC barcode with secondary data
        var secondaryCodetext = new HIBCLICSecondaryAndAdditionalDataCodetext();
        secondaryCodetext.BarcodeType = EncodeTypes.HIBCQRLIC;
        secondaryCodetext.Data = new SecondaryAndAdditionalData
        {
            ExpiryDate = DateTime.Now.AddMonths(6),
            ExpiryDateFormat = HIBCLICDateFormat.MMDDYY,
            Quantity = 25,
            LotNumber = "LOT12345",
            SerialNumber = "SN98765",
            DateOfManufacture = DateTime.Now.AddYears(-1)
        };
        secondaryCodetext.LinkCharacter = 'S';

        using (var generator = new ComplexBarcodeGenerator(secondaryCodetext))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 10;
            generator.Save(imagePath);
        }

        // Verify the image was created
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read the barcode and extract secondary fields
        BaseDecodeType decodeType = DecodeType.HIBCQRLIC;
        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                HIBCLICComplexCodetext complex = ComplexCodetextReader.TryDecodeHIBCLIC(result.CodeText);
                var secondary = complex as HIBCLICSecondaryAndAdditionalDataCodetext;
                if (secondary == null)
                {
                    Console.WriteLine("No secondary HIBC LIC data found in this barcode.");
                    continue;
                }

                var data = secondary.Data;
                var jsonObject = new
                {
                    ExpiryDate = data.ExpiryDate,
                    ExpiryDateFormat = data.ExpiryDateFormat.ToString(),
                    Quantity = data.Quantity,
                    LotNumber = data.LotNumber,
                    SerialNumber = data.SerialNumber,
                    DateOfManufacture = data.DateOfManufacture
                };

                string json = JsonSerializer.Serialize(jsonObject, new JsonSerializerOptions { WriteIndented = true });
                Console.WriteLine(json);
            }
        }

        // Clean up temporary files
        try
        {
            File.Delete(imagePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program outcome
        }
    }
}