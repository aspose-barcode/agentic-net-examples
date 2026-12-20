// Title: Batch decode Swiss QR codes and extract debtor names
// Description: Generates sample Swiss QR code images, reads them with BarCodeReader, parses the complex code text, and writes each debtor's name to a text file.
// Category-Description: This example belongs to the Aspose.BarCode suite covering barcode generation, recognition, and complex code parsing. It demonstrates using ComplexBarcodeGenerator to create Swiss QR codes, BarCodeReader to decode QR symbols, and ComplexCodetextReader to interpret the structured Swiss QR payload. Developers working with payment QR codes, invoice automation, or bulk barcode processing will find these APIs essential for creating, reading, and extracting data from complex symbologies.
// Prompt: Batch read supplied Swiss QR PNG files, decode QR with BarCodeReader and parse CodeText using ComplexCodetextReader.TryDecodeSwissQR, write each Bill.Debtor.Name to debtors.txt.
// Tags: swiss qr, barcode reading, complex barcode, file output, aspose.barcode, aspose.barcode.complexbarcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates batch generation, decoding, and data extraction of Swiss QR codes using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample QR images, decodes them, extracts debtor names, and writes the names to a text file.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for sample QR images
        string tempFolder = Path.Combine(Path.GetTempPath(), "SwissQRBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Sample debtor names to embed in the generated QR codes
        var sampleDebtors = new List<string> { "Alice Müller", "Bob Schneider", "Clara Fischer" };
        var imagePaths = new List<string>();

        // -----------------------------------------------------------------
        // Generate sample Swiss QR Code images and store their file paths
        // -----------------------------------------------------------------
        for (int i = 0; i < sampleDebtors.Count; i++)
        {
            var swissCode = new SwissQRCodetext
            {
                Bill =
                {
                    Version = SwissQRBill.QrBillStandardVersion.V2_0,
                    Account = "CH4431999123000889012",
                    Amount = 100.00m + i,
                    Currency = "CHF",
                    Reference = $"21000000000{i:D3}39471430009017",
                    Creditor = new Address
                    {
                        Name = "Creditor Corp",
                        Street = "Main Street",
                        HouseNo = "1",
                        PostalCode = "8000",
                        Town = "Zurich",
                        CountryCode = "CH"
                    },
                    Debtor = new Address
                    {
                        Name = sampleDebtors[i],
                        Street = "Sample Street",
                        HouseNo = (i + 1).ToString(),
                        PostalCode = "3000",
                        Town = "Bern",
                        CountryCode = "CH"
                    }
                }
            };

            // Generate the QR code image and save it to the temporary folder
            using (var generator = new ComplexBarcodeGenerator(swissCode))
            {
                string filePath = Path.Combine(tempFolder, $"SwissQR_{i + 1}.png");
                generator.Save(filePath);
                imagePaths.Add(filePath);
            }
        }

        // List to collect debtor names extracted from decoded barcodes
        var decodedDebtors = new List<string>();

        // ---------------------------------------------------------------
        // Decode each generated image, parse the complex code text, and
        // collect the debtor name if present.
        // ---------------------------------------------------------------
        foreach (string imgPath in imagePaths)
        {
            if (!File.Exists(imgPath))
            {
                Console.WriteLine($"File not found: {imgPath}");
                continue;
            }

            BaseDecodeType decodeType = DecodeType.QR;
            using (var reader = new BarCodeReader(imgPath, decodeType))
            {
                try
                {
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        // Attempt to decode the Swiss QR payload
                        SwissQRCodetext decoded = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                        if (decoded == null) continue;

                        // Extract debtor name from the decoded structure
                        string debtorName = decoded.Bill.Debtor?.Name;
                        if (!string.IsNullOrEmpty(debtorName))
                        {
                            decodedDebtors.Add(debtorName);
                            Console.WriteLine($"Decoded debtor: {debtorName}");
                        }
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Error reading image '{imgPath}': {ex.Message}");
                }
            }
        }

        // ---------------------------------------------------------------
        // Write all collected debtor names to a single text file.
        // ---------------------------------------------------------------
        string outputFile = Path.Combine(tempFolder, "debtors.txt");
        try
        {
            File.WriteAllLines(outputFile, decodedDebtors);
            Console.WriteLine($"Debtor names written to: {outputFile}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}