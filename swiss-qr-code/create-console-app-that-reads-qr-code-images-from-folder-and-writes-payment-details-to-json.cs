// Title: Generate Swiss QR Code images, read them, and export payment details to JSON
// Description: This example creates sample Swiss QR Code images, decodes the embedded payment information, and writes the extracted data to a formatted JSON file.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition for Swiss QR Bill (QR code) symbology. It showcases the ComplexBarcodeGenerator for creating QR codes, BarCodeReader for decoding, and JSON serialization for reporting. Ideal for developers building payment processing, invoicing, or batch QR code handling solutions using Aspose.BarCode APIs.
// Prompt: Create a console app that reads QR code images from a folder and writes payment details to JSON.
// Tags: qr code, payment, json, aspose.barcode, generation, recognition, swissqr, console

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating Swiss QR Code images, decoding them, and exporting payment details to JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample QR codes, reads them, extracts payment data, and writes a JSON report.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Create a dedicated temporary folder for generated images and the JSON report
        string tempFolder = Path.Combine(Path.GetTempPath(), "QrBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // ------------------------------------------------------------
        // Generate sample Swiss QR Code images
        // ------------------------------------------------------------
        int sampleCount = 3;
        List<string> imagePaths = new List<string>();
        for (int i = 0; i < sampleCount; i++)
        {
            var swiss = new SwissQRCodetext();
            swiss.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
            swiss.Bill.Account = "CH4431999123000889012";
            swiss.Bill.Amount = 1000.25m + i;
            swiss.Bill.Currency = "CHF";
            swiss.Bill.Reference = $"21000000000313947143000901{i}";
            swiss.Bill.Creditor = new Address
            {
                Name = $"Creditor {i}",
                Street = "Main Street",
                HouseNo = "1",
                PostalCode = "8000",
                Town = "Zurich",
                CountryCode = "CH"
            };
            swiss.Bill.Debtor = new Address
            {
                Name = $"Debtor {i}",
                Street = "Second Street",
                HouseNo = "2",
                PostalCode = "3000",
                Town = "Bern",
                CountryCode = "CH"
            };

            string imagePath = Path.Combine(tempFolder, $"SwissQR_{i}.png");
            using (var generator = new ComplexBarcodeGenerator(swiss))
            {
                // Configure QR code appearance
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
                generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

                // Save the generated QR code image
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
            imagePaths.Add(imagePath);
        }

        // ------------------------------------------------------------
        // Read each image and extract payment details
        // ------------------------------------------------------------
        var results = new List<object>();
        foreach (string path in imagePaths)
        {
            if (!File.Exists(path))
                continue;

            using (var reader = new BarCodeReader(path, DecodeType.QR))
            {
                foreach (var result in reader.ReadBarCodes())
                {
                    var swissResult = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                    if (swissResult == null)
                        continue;

                    var record = new
                    {
                        Version = swissResult.Bill.Version.ToString(),
                        Account = swissResult.Bill.Account,
                        Amount = swissResult.Bill.Amount,
                        Currency = swissResult.Bill.Currency,
                        Reference = swissResult.Bill.Reference,
                        CreditorName = swissResult.Bill.Creditor.Name,
                        DebtorName = swissResult.Bill.Debtor.Name
                    };
                    results.Add(record);
                }
            }
        }

        // ------------------------------------------------------------
        // Write JSON output containing all extracted payment records
        // ------------------------------------------------------------
        string jsonPath = Path.Combine(tempFolder, "PaymentDetails.json");
        string json = JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(jsonPath, json);

        // Inform the user where the files are located
        Console.WriteLine($"Generated files are located at: {tempFolder}");
        Console.WriteLine($"JSON report: {jsonPath}");
    }
}