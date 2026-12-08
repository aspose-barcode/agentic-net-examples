// Title: Swiss QR Bill Barcode Generation with Validation of Mandatory Fields
// Description: Demonstrates creating a Swiss QR Bill barcode, validating required fields, and handling validation errors before generating the image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of SwissQRCodetext and ComplexBarcodeGenerator classes to produce Swiss QR Bill barcodes. Developers commonly need to validate mandatory bill fields (e.g., creditor name, account) to avoid generating invalid barcodes. The pattern shown here is typical for financial document automation where data integrity is critical.
// Prompt: Implement error handling for missing mandatory fields when constructing SwissQRCodetext to prevent invalid barcode generation.
// Tags: swissqr, barcode, validation, generation, aspose.barcode, complexbarcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Swiss QR Bill barcode, validates mandatory fields,
/// and demonstrates error handling for missing data.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Builds a Swiss QR Bill, validates it,
    /// and generates a barcode image, handling validation errors gracefully.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated barcode image.
        string outputPath = Path.Combine(Path.GetTempPath(), "SwissQRBill.png");

        // --------------------------------------------------------------------
        // Construct Swiss QR Code text with an intentionally missing mandatory Creditor.Name.
        // --------------------------------------------------------------------
        SwissQRCodetext swissQRCode = new SwissQRCodetext();
        swissQRCode.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissQRCode.Bill.Account = "CH4431999123000889012";
        swissQRCode.Bill.Amount = 1000.25m;
        swissQRCode.Bill.Currency = "CHF";
        swissQRCode.Bill.Reference = "210000000003139471430009017";

        // Set Creditor address without the mandatory Name field to trigger validation.
        swissQRCode.Bill.Creditor = new Address
        {
            // Name is intentionally omitted.
            Street = "Musterstrasse",
            HouseNo = "12b",
            PostalCode = "8200",
            Town = "Zürich",
            CountryCode = "CH"
        };

        // Optional Debtor address (included for completeness).
        swissQRCode.Bill.Debtor = new Address
        {
            Name = "Muster AG",
            Street = "Musterstrasse",
            HouseNo = "1",
            PostalCode = "3030",
            Town = "Bern",
            CountryCode = "CH"
        };

        // --------------------------------------------------------------------
        // First attempt: validation should fail due to missing Creditor.Name.
        // --------------------------------------------------------------------
        try
        {
            ValidateSwissQR(swissQRCode);
            GenerateBarcode(swissQRCode, outputPath);
            Console.WriteLine("Barcode generated successfully (unexpected).");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Validation error: {ex.Message}");
        }

        // --------------------------------------------------------------------
        // Fix the missing mandatory field and retry.
        // --------------------------------------------------------------------
        swissQRCode.Bill.Creditor.Name = "John Doe";

        // Second attempt: validation should succeed and barcode will be generated.
        try
        {
            ValidateSwissQR(swissQRCode);
            GenerateBarcode(swissQRCode, outputPath);
            Console.WriteLine($"Barcode generated successfully at: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }

    /// <summary>
    /// Validates the Swiss QR Bill data, ensuring all mandatory fields are present and correct.
    /// Throws <see cref="ArgumentException"/> for any validation failure.
    /// </summary>
    /// <param name="codetext">The SwissQRCodetext instance to validate.</param>
    static void ValidateSwissQR(SwissQRCodetext codetext)
    {
        if (codetext == null) throw new ArgumentNullException(nameof(codetext));

        var bill = codetext.Bill;
        if (bill == null) throw new ArgumentException("Bill is required.");

        if (bill.Creditor == null) throw new ArgumentException("Creditor address is required.");

        if (string.IsNullOrWhiteSpace(bill.Creditor.Name))
            throw new ArgumentException("Creditor Name is mandatory.");

        if (string.IsNullOrWhiteSpace(bill.Creditor.CountryCode))
            throw new ArgumentException("Creditor CountryCode is mandatory.");

        if (string.IsNullOrWhiteSpace(bill.Account))
            throw new ArgumentException("Account is mandatory.");

        if (bill.Amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.");

        if (!Enum.IsDefined(typeof(SwissQRBill.QrBillStandardVersion), bill.Version))
            throw new ArgumentException("Bill Version is mandatory.");
    }

    /// <summary>
    /// Generates a barcode image from the provided Swiss QR Code text and saves it to the specified path.
    /// </summary>
    /// <param name="codetext">The SwissQRCodetext containing barcode data.</param>
    /// <param name="outputPath">File system path where the barcode image will be saved.</param>
    static void GenerateBarcode(SwissQRCodetext codetext, string outputPath)
    {
        // Use ComplexBarcodeGenerator to create the barcode based on the Swiss QR Code text.
        using (var generator = new ComplexBarcodeGenerator(codetext))
        {
            // Set the X-dimension (module size) to 4 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            // Save the generated barcode image to the specified file.
            generator.Save(outputPath);
        }
    }
}