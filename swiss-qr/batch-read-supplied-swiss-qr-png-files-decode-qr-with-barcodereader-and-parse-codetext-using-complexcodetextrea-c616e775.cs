// Title: Batch decode Swiss QR Code images and extract creditor postal codes
// Description: Demonstrates how to generate multiple Swiss QR Code PNG files, read them with BarCodeReader, parse the complex code text, and write each creditor's postal code to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, focusing on Swiss QR (QR Bill) handling. It showcases the use of ComplexBarcodeGenerator for creating Swiss QR codes, BarCodeReader for decoding QR symbols, and ComplexCodetextReader for parsing the structured bill data. Developers working with payment QR codes can use these APIs to automate batch processing, validation, and data extraction tasks.
// Prompt: Batch read supplied Swiss QR PNG files, decode QR with BarCodeReader and parse CodeText using ComplexCodetextReader.TryDecodeSwissQR, write each Bill.Creditor.PostalCode to postal_codes.txt.
// Tags: swissqr, batch-processing, barcode-decoding, file-output, aspose-barcodereader, aspose-complexcodetextreader

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates batch generation, decoding, and data extraction of Swiss QR Code images.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the sample. Generates sample Swiss QR codes, reads them, extracts creditor postal codes,
    /// and writes the results to a text file.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Create a dedicated temporary folder for the sample images
        string tempFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // List to hold generated file paths
        var imageFiles = new System.Collections.Generic.List<string>();

        // Generate a few sample Swiss QR Code images
        for (int i = 1; i <= 3; i++)
        {
            // Prepare Swiss QR code data
            var swissCode = new SwissQRCodetext();
            swissCode.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
            swissCode.Bill.Account = "CH4431999123000889012";
            swissCode.Bill.Amount = 100.0m * i;
            swissCode.Bill.Currency = "CHF";
            swissCode.Bill.Reference = $"21000000000{i:D6}";
            swissCode.Bill.Creditor = new Address
            {
                Name = $"Creditor {i}",
                Street = "Main Street",
                HouseNo = "1",
                PostalCode = $"800{i}",
                Town = "Zurich",
                CountryCode = "CH"
            };
            swissCode.Bill.Debtor = new Address
            {
                Name = $"Debtor {i}",
                Street = "Second Street",
                HouseNo = "2",
                PostalCode = $"300{i}",
                Town = "Bern",
                CountryCode = "CH"
            };

            // Generate the barcode image and save as PNG
            string imagePath = Path.Combine(tempFolder, $"SwissQR_{i}.png");
            using (var generator = new ComplexBarcodeGenerator(swissCode))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }

            imageFiles.Add(imagePath);
        }

        // Output file for postal codes (created in the current working directory)
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "postal_codes.txt");
        // Ensure the file is empty before writing
        File.WriteAllText(outputFile, string.Empty, Encoding.UTF8);

        // Process each generated image
        foreach (string filePath in imageFiles)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                continue;
            }

            try
            {
                // Initialize the reader for QR codes
                using (var reader = new BarCodeReader(filePath, DecodeType.QR))
                {
                    // Iterate through all detected barcodes in the image
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        // Parse the complex Swiss QR code text
                        SwissQRCodetext decoded = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                        if (decoded == null) continue;

                        // Extract creditor postal code (fallback to empty string if null)
                        string postalCode = decoded.Bill.Creditor.PostalCode ?? string.Empty;
                        // Append the postal code to the output file
                        File.AppendAllText(outputFile, postalCode + Environment.NewLine, Encoding.UTF8);
                    }
                }
            }
            catch (ArgumentException ex) when (ex.Message.Contains("Image loading failed"))
            {
                // Handle unreadable or corrupted image files gracefully
                Console.WriteLine($"Skipping unreadable file: {filePath}");
            }
        }

        Console.WriteLine($"Postal codes written to: {outputFile}");
    }
}