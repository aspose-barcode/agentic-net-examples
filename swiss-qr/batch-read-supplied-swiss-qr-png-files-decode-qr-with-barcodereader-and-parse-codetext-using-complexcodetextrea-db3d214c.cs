using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

class Program
{
    static void Main()
    {
        // Create a dedicated temporary folder
        string tempFolder = Path.Combine(Path.GetTempPath(), "SwissQRBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Sample towns for generated QR codes
        string[] towns = { "Zurich", "Geneva", "Basel" };

        // Generate sample Swiss QR Code PNG files
        for (int i = 0; i < towns.Length; i++)
        {
            var swissQRCode = new SwissQRCodetext();
            swissQRCode.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
            swissQRCode.Bill.Account = "CH4431999123000889012";
            swissQRCode.Bill.Amount = 100.0m + i;
            swissQRCode.Bill.Currency = "CHF";
            swissQRCode.Bill.Reference = "2100000000031394714300090" + (i + 1);
            swissQRCode.Bill.Creditor = new Address
            {
                Name = "Creditor " + (i + 1),
                Street = "Main Street",
                HouseNo = "1",
                PostalCode = "8000",
                Town = towns[i],
                CountryCode = "CH"
            };
            swissQRCode.Bill.Debtor = new Address
            {
                Name = "Debtor " + (i + 1),
                Street = "Second Street",
                HouseNo = "2",
                PostalCode = "3000",
                Town = "Bern",
                CountryCode = "CH"
            };

            string filePath = Path.Combine(tempFolder, $"SwissQR_{i + 1}.png");
            using (var generator = new ComplexBarcodeGenerator(swissQRCode))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
                generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
        }

        // Prepare output file
        string outputFile = Path.Combine(tempFolder, "towns.txt");
        if (File.Exists(outputFile))
            File.Delete(outputFile);

        // Batch read and extract towns
        string[] pngFiles = Directory.GetFiles(tempFolder, "*.png");
        foreach (string pngFile in pngFiles)
        {
            if (!File.Exists(pngFile))
                continue;

            try
            {
                using (var reader = new BarCodeReader(pngFile, DecodeType.QR))
                {
                    foreach (var result in reader.ReadBarCodes())
                    {
                        SwissQRCodetext decoded = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                        if (decoded == null)
                            continue;

                        string town = decoded.Bill.Creditor.Town;
                        if (!string.IsNullOrEmpty(town))
                        {
                            File.AppendAllText(outputFile, town + Environment.NewLine);
                        }
                    }
                }
            }
            catch (ArgumentException)
            {
                // Image loading failed; skip this file
                continue;
            }
        }

        // Optional: display the path of the output file
        Console.WriteLine("Towns written to: " + outputFile);
    }
}