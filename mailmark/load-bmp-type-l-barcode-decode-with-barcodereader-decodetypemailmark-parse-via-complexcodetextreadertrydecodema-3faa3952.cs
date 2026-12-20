using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

class Program
{
    static void Main()
    {
        string imagePath = "Mailmark4State.bmp";
        string outputPath = "ItemID.txt";

        if (!File.Exists(imagePath))
        {
            // Create a Mailmark 4-state barcode (Type L) and save as BMP
            MailmarkCodetext mailmarkCode = new MailmarkCodetext();
            mailmarkCode.Format = 4;
            mailmarkCode.VersionID = 1;
            mailmarkCode.Class = "0";
            mailmarkCode.SupplychainID = 384224;
            mailmarkCode.ItemID = 16563762;
            mailmarkCode.DestinationPostCodePlusDPS = "EF61AH8T ";

            using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmarkCode))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Save(imagePath, BarCodeImageFormat.Bmp);
            }
        }

        // Read the barcode and extract ItemID
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            BarCodeResult[] results = reader.ReadBarCodes();
            if (results.Length > 0)
            {
                MailmarkCodetext decoded = ComplexCodetextReader.TryDecodeMailmark(results[0].CodeText);
                if (decoded != null)
                {
                    int itemId = decoded.ItemID;
                    File.WriteAllText(outputPath, itemId.ToString());
                }
            }
        }
    }
}