// Title: Batch decode Swiss QR codes and export references to CSV
// Description: Demonstrates how to generate Swiss QR code images, read them with BarCodeReader, decode the complex code text, and write each bill reference to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode batch processing category, showcasing the use of BarCodeReader, ComplexBarcodeGenerator, and ComplexCodetextReader for Swiss QR (QR‑bill) symbology. Typical use cases include bulk validation of QR‑bill images and extracting payment references for accounting systems. Developers often need to generate test QR images, decode them, and export data such as references, amounts, or creditor details.
// Prompt: Batch read supplied Swiss QR PNG files, decode QR with BarCodeReader and parse CodeText using ComplexCodetextReader.TryDecodeSwissQR, write each Bill.Reference to references.csv.
// Tags: swissqr, qr-bill, barcode, batch-processing, csv, aspose.barcode, aspose.barcode.recognition, aspose.barcode.complexbarcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates batch generation, decoding, and extraction of Swiss QR (QR‑Bill) references using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample Swiss QR images, reads them, extracts the bill reference, and writes the references to a CSV file.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for generated images and output CSV.
        string tempFolder = Path.Combine(Path.GetTempPath(), "SwissQRBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Sample bill references to embed in the generated QR codes.
        var references = new List<string>
        {
            "210000000003139471430009017",
            "210000000003139471430009018",
            "210000000003139471430009019"
        };
        var filePaths = new List<string>();

        // --------------------------------------------------------------------
        // Generate Swiss QR Code images with the sample references.
        // --------------------------------------------------------------------
        for (int i = 0; i < references.Count; i++)
        {
            var swissQRCode = new SwissQRCodetext
            {
                Bill =
                {
                    Version = SwissQRBill.QrBillStandardVersion.V2_0,
                    Account = "CH4431999123000889012",
                    Amount = 1000.25m,
                    Currency = "CHF",
                    Reference = references[i],
                    Creditor = new Address
                    {
                        Name = "Creditor Name",
                        Street = "Creditor Street",
                        HouseNo = "1",
                        PostalCode = "8000",
                        Town = "Zurich",
                        CountryCode = "CH"
                    },
                    Debtor = new Address
                    {
                        Name = "Debtor Name",
                        Street = "Debtor Street",
                        HouseNo = "2",
                        PostalCode = "3000",
                        Town = "Bern",
                        CountryCode = "CH"
                    }
                }
            };

            string filePath = Path.Combine(tempFolder, $"SwissQR_{i + 1}.png");
            using (var generator = new ComplexBarcodeGenerator(swissQRCode))
            {
                // Configure QR code appearance.
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
                generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;
                generator.Save(filePath);
            }
            filePaths.Add(filePath);
        }

        // --------------------------------------------------------------------
        // Prepare CSV output file and write header.
        // --------------------------------------------------------------------
        string csvPath = Path.Combine(tempFolder, "references.csv");
        using (var writer = new StreamWriter(csvPath, false))
        {
            writer.WriteLine("Reference");

            // ----------------------------------------------------------------
            // Process each generated image: decode QR, extract reference, write.
            // ----------------------------------------------------------------
            foreach (string imagePath in filePaths)
            {
                if (!File.Exists(imagePath))
                {
                    Console.WriteLine($"File not found: {imagePath}");
                    continue;
                }

                try
                {
                    // Use BarCodeReader to decode QR codes from the image.
                    BaseDecodeType decodeType = DecodeType.QR;
                    using (var reader = new BarCodeReader(imagePath, decodeType))
                    {
                        foreach (BarCodeResult result in reader.ReadBarCodes())
                        {
                            // Parse the complex Swiss QR code text.
                            SwissQRCodetext swissResult = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                            if (swissResult == null) continue;

                            // Write the extracted reference to the CSV.
                            string reference = swissResult.Bill.Reference;
                            writer.WriteLine(reference);
                        }
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Skipping file due to load error: {imagePath}. Message: {ex.Message}");
                }
            }
        }

        Console.WriteLine($"References written to: {csvPath}");
    }
}