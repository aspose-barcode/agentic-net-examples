// Title: Read raw encoded text from a Swiss QR Code and handle decoding exceptions
// Description: This example generates a Swiss QR Code, saves it to a temporary file, reads the image back, extracts the raw CodeText, and parses the Swiss QR data while gracefully handling any decoding errors.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition of complex barcodes, specifically Swiss QR Codes used for payment slips. It showcases the ComplexBarcodeGenerator, BarCodeReader, DecodeType.QR, and ComplexCodetextReader APIs. Developers often need to create QR payment codes, read them from images, and safely handle malformed or unreadable data—common tasks in finance and invoicing applications.
// Prompt: Read raw encoded text from a Swiss QR Code image and gracefully handle possible decoding exceptions.
// Tags: swissqr, qr, barcode, generation, recognition, complexbarcode, exception-handling, csharp

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating, reading, and parsing a Swiss QR Code using Aspose.BarCode,
/// with proper error handling and temporary file cleanup.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a Swiss QR Code, reads it, and outputs parsed fields.
    /// </summary>
    static void Main()
    {
        // Ensure Unicode characters are displayed correctly in the console.
        Console.OutputEncoding = Encoding.Unicode;

        // Create a unique temporary directory for the generated image.
        string tempDir = Path.Combine(Path.GetTempPath(), "SwissQR_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string imagePath = Path.Combine(tempDir, "SwissQR.png");

        // ------------------------------------------------------------
        // Generate a sample Swiss QR Code image
        // ------------------------------------------------------------
        try
        {
            SwissQRCodetext swissQRCode = new SwissQRCodetext();
            swissQRCode.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
            swissQRCode.Bill.Account = "CH4431999123000889012";
            swissQRCode.Bill.Amount = 1000.25m;
            swissQRCode.Bill.Currency = "CHF";
            swissQRCode.Bill.Reference = "210000000003139471430009017";
            swissQRCode.Bill.Creditor = new Address
            {
                Name = "Muster & Söhne",
                Street = "Musterstrasse",
                HouseNo = "12b",
                PostalCode = "8200",
                Town = "Zürich",
                CountryCode = "CH"
            };
            swissQRCode.Bill.Debtor = new Address
            {
                Name = "Muster AG",
                Street = "Musterstrasse",
                HouseNo = "1",
                PostalCode = "3030",
                Town = "Bern",
                CountryCode = "CH"
            };

            // Use ComplexBarcodeGenerator to create the QR image.
            using (var generator = new ComplexBarcodeGenerator(swissQRCode))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
                generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;
                generator.Save(imagePath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating Swiss QR Code: {ex.Message}");
            return;
        }

        // Verify that the image was created successfully.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Generated image not found.");
            return;
        }

        // ------------------------------------------------------------
        // Read and decode the Swiss QR Code
        // ------------------------------------------------------------
        try
        {
            using (var reader = new BarCodeReader(imagePath, DecodeType.QR))
            {
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Output the raw encoded text.
                    Console.WriteLine($"Raw CodeText: {result.CodeText}");

                    // Attempt to parse the Swiss QR specific data.
                    SwissQRCodetext decoded = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                    if (decoded != null)
                    {
                        Console.WriteLine($"Version: {decoded.Bill.Version}");
                        Console.WriteLine($"Account: {decoded.Bill.Account}");
                        Console.WriteLine($"Amount: {decoded.Bill.Amount}");
                        Console.WriteLine($"Currency: {decoded.Bill.Currency}");
                        Console.WriteLine($"Reference: {decoded.Bill.Reference}");
                        Console.WriteLine($"Creditor: {decoded.Bill.Creditor.Name}");
                        Console.WriteLine($"Debtor: {decoded.Bill.Debtor.Name}");
                    }
                    else
                    {
                        Console.WriteLine("Failed to parse Swiss QR Code text.");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading Swiss QR Code: {ex.Message}");
        }
        finally
        {
            // ------------------------------------------------------------
            // Cleanup temporary files
            // ------------------------------------------------------------
            try
            {
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, true);
                }
            }
            catch
            {
                // Ignored – cleanup failures should not affect program flow.
            }
        }
    }
}