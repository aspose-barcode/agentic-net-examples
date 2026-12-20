using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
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

        // Sample data for generating Swiss QR codes
        var sampleCreditorNames = new List<string>
        {
            "Alpha Corp",
            "Beta Ltd",
            "Gamma GmbH"
        };

        var generatedFiles = new List<string>();

        // Generate sample Swiss QR code images
        for (int i = 0; i < sampleCreditorNames.Count; i++)
        {
            var swissCodetext = new SwissQRCodetext();
            swissCodetext.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
            swissCodetext.Bill.Account = "CH4431999123000889012";
            swissCodetext.Bill.Amount = 100.00m + i;
            swissCodetext.Bill.Currency = "CHF";
            swissCodetext.Bill.Reference = $"21000000000{i:D3}";
            swissCodetext.Bill.Creditor = new Address
            {
                Name = sampleCreditorNames[i],
                Street = "Main Street",
                HouseNo = "1",
                PostalCode = "8000",
                Town = "Zurich",
                CountryCode = "CH"
            };
            swissCodetext.Bill.Debtor = new Address
            {
                Name = "Demo Debtor",
                Street = "Second Street",
                HouseNo = "2",
                PostalCode = "3000",
                Town = "Bern",
                CountryCode = "CH"
            };

            string filePath = Path.Combine(tempFolder, $"SwissQR_{i}.png");
            using (var generator = new ComplexBarcodeGenerator(swissCodetext))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Save(filePath);
            }
            generatedFiles.Add(filePath);
        }

        var creditorNames = new List<string>();

        // Read each generated image and extract creditor name
        foreach (string file in generatedFiles)
        {
            if (!File.Exists(file))
            {
                Console.WriteLine($"File not found: {file}");
                continue;
            }

            BaseDecodeType decodeType = DecodeType.QR;
            try
            {
                using (var reader = new BarCodeReader(file, decodeType))
                {
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        SwissQRCodetext decoded = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                        if (decoded != null && decoded.Bill?.Creditor?.Name != null)
                        {
                            creditorNames.Add(decoded.Bill.Creditor.Name);
                        }
                    }
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Skipping file due to load error: {file}. Message: {ex.Message}");
            }
        }

        // Write creditor names to creditors.txt
        string outputPath = Path.Combine(tempFolder, "creditors.txt");
        File.WriteAllLines(outputPath, creditorNames);
        Console.WriteLine($"Creditor names written to: {outputPath}");
    }
}