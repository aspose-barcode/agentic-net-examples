// Title: HIBC Code128LIC Barcode Generation and Checksum Validation
// Description: Demonstrates generating a HIBC Code128LIC barcode with Aspose.BarCode, saving it to a memory stream, and verifying its checksum after decoding.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of ComplexBarcodeGenerator for HIBC primary data, BarCodeReader for decoding, and the ChecksumValidation setting to ensure data integrity. Developers working with healthcare or logistics barcodes often need to create HIBC-compliant symbols and validate them programmatically; this snippet provides a concise reference for those common tasks.
// Prompt: Validate that the generated barcode complies with HIBC specifications by checking its checksum after creation.
// Tags: hibc,code128lic,barcode generation,checksum validation,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a HIBC Code128LIC barcode, saves it to a memory stream,
/// and validates its checksum using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Constructs HIBC primary data, creates the barcode, decodes it,
    /// and checks that the decoded text matches the original and that the checksum is valid.
    /// </summary>
    static void Main()
    {
        // Construct HIBC primary data codetext
        var primaryCodetext = new HIBCLICPrimaryDataCodetext
        {
            BarcodeType = EncodeTypes.HIBCCode128LIC,
            Data = new PrimaryData
            {
                ProductOrCatalogNumber = "12345",
                LabelerIdentificationCode = "A999",
                UnitOfMeasureID = 1
            }
        };

        // Generate barcode image and write it to a memory stream
        using (var generator = new ComplexBarcodeGenerator(primaryCodetext))
        using (var ms = new MemoryStream())
        {
            generator.Save(ms, BarCodeImageFormat.Png);
            ms.Position = 0; // Reset stream position for reading

            // Decode the barcode and enable checksum validation
            using (var reader = new BarCodeReader(ms, DecodeType.HIBCCode128LIC))
            {
                reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On;
                bool isValid = false;

                // Iterate through all detected barcodes (should be only one)
                foreach (var result in reader.ReadBarCodes())
                {
                    // If we reach this point, the checksum passed
                    string originalCodeText = primaryCodetext.GetConstructedCodetext();
                    isValid = !string.IsNullOrEmpty(result.CodeText) && result.CodeText == originalCodeText;

                    Console.WriteLine($"Decoded CodeText: {result.CodeText}");
                    Console.WriteLine($"Checksum valid: {isValid}");
                }

                // Inform the user if no valid barcode was found or checksum mismatched
                if (!isValid)
                {
                    Console.WriteLine("No valid barcode detected or checksum mismatch.");
                }
            }
        }
    }
}