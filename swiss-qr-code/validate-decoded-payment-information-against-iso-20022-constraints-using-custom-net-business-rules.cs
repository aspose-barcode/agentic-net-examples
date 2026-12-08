// Title: Swiss QR Bill Generation, Decoding, and ISO 20022 Validation
// Description: Demonstrates creating a Swiss QR Code (QR‑Bill) with payment data, decoding it, and validating the extracted fields against ISO 20022 constraints using custom .NET rules.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode category, showcasing the use of ComplexBarcodeGenerator, SwissQRCodetext, and BarCodeReader to work with QR‑Bill data. Developers building payment solutions often need to generate QR‑Bill barcodes, read them back, and enforce ISO 20022 validation rules such as IBAN format, amount precision, and address completeness.
// Prompt: Validate decoded payment information against ISO 20022 constraints using custom .NET business rules.
// Tags: qr, swiss-qr-bill, iso20022, validation, barcode generation, barcode recognition, complex barcode, aspnet, c#

using System;
using System.IO;
using System.Text.RegularExpressions;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generation, decoding, and validation of a Swiss QR Bill using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Swiss QR Code, decodes it, and validates the payment information.
    /// </summary>
    static void Main()
    {
        // Sample payment data complying with ISO 20022 / Swiss QR Bill guidelines
        string account = "CH4431999123000889012";
        decimal amount = 1000.25m;
        string currency = "CHF";
        string reference = "210000000003139471430009017";
        string creditorName = "Muster & Söhne";
        string creditorStreet = "Musterstrasse";
        string creditorHouseNo = "12b";
        string creditorPostalCode = "8200";
        string creditorTown = "Zürich";
        string creditorCountry = "CH";
        string debtorName = "Muster AG";
        string debtorStreet = "Musterstrasse";
        string debtorHouseNo = "1";
        string debtorPostalCode = "3030";
        string debtorTown = "Bern";
        string debtorCountry = "CH";

        // Build Swiss QR Code complex codetext
        SwissQRCodetext swissQRCode = new SwissQRCodetext();
        swissQRCode.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissQRCode.Bill.Account = account;
        swissQRCode.Bill.Amount = amount;
        swissQRCode.Bill.Currency = currency;
        swissQRCode.Bill.Reference = reference;
        swissQRCode.Bill.Creditor = new Address
        {
            Name = creditorName,
            Street = creditorStreet,
            HouseNo = creditorHouseNo,
            PostalCode = creditorPostalCode,
            Town = creditorTown,
            CountryCode = creditorCountry
        };
        swissQRCode.Bill.Debtor = new Address
        {
            Name = debtorName,
            Street = debtorStreet,
            HouseNo = debtorHouseNo,
            PostalCode = debtorPostalCode,
            Town = debtorTown,
            CountryCode = debtorCountry
        };

        // Generate barcode image into a memory stream
        using (MemoryStream barcodeStream = new MemoryStream())
        {
            using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(swissQRCode))
            {
                // Configure QR code appearance and encoding
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
                generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

                // Save the generated barcode as PNG into the stream
                generator.Save(barcodeStream, BarCodeImageFormat.Png);
            }

            // Reset stream position for reading
            barcodeStream.Position = 0;

            // Read and decode the barcode
            BaseDecodeType decodeType = DecodeType.QR;
            using (BarCodeReader reader = new BarCodeReader(barcodeStream, decodeType))
            {
                // Ensure checksum validation is active (default)
                reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On;

                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Attempt to decode Swiss QR Code specific codetext
                    SwissQRCodetext decoded = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                    if (decoded == null)
                    {
                        Console.WriteLine("Failed to decode Swiss QR Code.");
                        continue;
                    }

                    // Output decoded fields
                    Console.WriteLine("Decoded Swiss QR Code:");
                    Console.WriteLine($"Version: {decoded.Bill.Version}");
                    Console.WriteLine($"Account: {decoded.Bill.Account}");
                    Console.WriteLine($"Amount: {decoded.Bill.Amount}");
                    Console.WriteLine($"Currency: {decoded.Bill.Currency}");
                    Console.WriteLine($"Reference: {decoded.Bill.Reference}");
                    Console.WriteLine($"Creditor: {decoded.Bill.Creditor.Name}");
                    Console.WriteLine($"Debtor: {decoded.Bill.Debtor.Name}");

                    // Validate decoded data against custom ISO 20022 rules
                    bool isValid = ValidateSwissQR(decoded);
                    Console.WriteLine($"Overall validation: {(isValid ? "PASS" : "FAIL")}");
                }
            }
        }
    }

    /// <summary>
    /// Performs custom validation of a decoded Swiss QR Bill according to ISO 20022 constraints.
    /// </summary>
    /// <param name="codetext">The decoded Swiss QR Code data.</param>
    /// <returns>True if all checks pass; otherwise false.</returns>
    static bool ValidateSwissQR(SwissQRCodetext codetext)
    {
        bool valid = true;

        // Validate IBAN (basic pattern)
        if (!IsValidIban(codetext.Bill.Account))
        {
            Console.WriteLine("Invalid IBAN.");
            valid = false;
        }

        // Validate amount (positive, max two decimal places)
        if (codetext.Bill.Amount <= 0)
        {
            Console.WriteLine("Amount must be positive.");
            valid = false;
        }
        else if (Decimal.Round(codetext.Bill.Amount, 2) != codetext.Bill.Amount)
        {
            Console.WriteLine("Amount must have at most two decimal places.");
            valid = false;
        }

        // Validate currency (must be CHF)
        if (!string.Equals(codetext.Bill.Currency, "CHF", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Currency must be CHF.");
            valid = false;
        }

        // Validate reference (non‑empty)
        if (string.IsNullOrWhiteSpace(codetext.Bill.Reference))
        {
            Console.WriteLine("Reference is required.");
            valid = false;
        }

        // Validate creditor address fields (all required)
        if (string.IsNullOrWhiteSpace(codetext.Bill.Creditor.Name) ||
            string.IsNullOrWhiteSpace(codetext.Bill.Creditor.Street) ||
            string.IsNullOrWhiteSpace(codetext.Bill.Creditor.HouseNo) ||
            string.IsNullOrWhiteSpace(codetext.Bill.Creditor.PostalCode) ||
            string.IsNullOrWhiteSpace(codetext.Bill.Creditor.Town) ||
            string.IsNullOrWhiteSpace(codetext.Bill.Creditor.CountryCode))
        {
            Console.WriteLine("Creditor address is incomplete.");
            valid = false;
        }

        // Validate debtor address fields (optional but if present, must be complete)
        if (codetext.Bill.Debtor != null)
        {
            if (string.IsNullOrWhiteSpace(codetext.Bill.Debtor.Name) ||
                string.IsNullOrWhiteSpace(codetext.Bill.Debtor.Street) ||
                string.IsNullOrWhiteSpace(codetext.Bill.Debtor.HouseNo) ||
                string.IsNullOrWhiteSpace(codetext.Bill.Debtor.PostalCode) ||
                string.IsNullOrWhiteSpace(codetext.Bill.Debtor.Town) ||
                string.IsNullOrWhiteSpace(codetext.Bill.Debtor.CountryCode))
            {
                Console.WriteLine("Debtor address is incomplete.");
                valid = false;
            }
        }

        return valid;
    }

    /// <summary>
    /// Performs a basic IBAN format check using a regular expression.
    /// </summary>
    /// <param name="iban">The IBAN string to validate.</param>
    /// <returns>True if the IBAN matches the basic pattern; otherwise false.</returns>
    static bool IsValidIban(string iban)
    {
        if (string.IsNullOrWhiteSpace(iban))
            return false;

        // Basic IBAN pattern: two letters followed by 13‑34 alphanumeric characters
        return Regex.IsMatch(iban, @"^[A-Z]{2}[0-9A-Z]{13,34}$", RegexOptions.IgnoreCase);
    }
}