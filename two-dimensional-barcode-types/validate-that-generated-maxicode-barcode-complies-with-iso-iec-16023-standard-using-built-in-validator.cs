// Title: Validate MaxiCode barcode against ISO/IEC 16023 using Aspose.BarCode
// Description: Demonstrates generating a MaxiCode (Mode 2) barcode, saving it as PNG, and verifying its data by decoding the image. The example shows a practical way to ensure the barcode complies with ISO/IEC 16023 specifications.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It uses ComplexBarcodeGenerator to create a MaxiCode symbol and BarCodeReader to decode it. Developers working with high‑density 2‑D barcodes such as MaxiCode often need to generate symbols for shipping labels and validate them against the ISO/IEC 16023 standard; this snippet illustrates the typical workflow using the key API classes ComplexBarcodeGenerator, MaxiCodeCodetextMode2, BarCodeReader, and DecodeType.
// Prompt: Validate that the generated MaxiCode barcode complies with ISO/IEC 16023 standard using built‑in validator.
// Tags: maxicode, barcode, generation, validation, iso-iec-16023, aspose.barcode, complexbarcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a MaxiCode barcode, saves it to a temporary file,
/// and validates the generated symbol by decoding it and comparing the extracted fields.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a MaxiCode (Mode 2) barcode, writes it to disk,
    /// then reads it back to confirm that the encoded data matches the original input.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare the output file path in the system temporary folder.
        // --------------------------------------------------------------------
        string outputPath = Path.Combine(Path.GetTempPath(), "maxicode.png");

        // --------------------------------------------------------------------
        // Build the MaxiCode codetext (Mode 2) with a standard second message.
        // --------------------------------------------------------------------
        var maxiCodeCodetext = new MaxiCodeCodetextMode2
        {
            PostalCode = "524032140",      // 9‑digit USA postal code
            CountryCode = 56,
            ServiceCategory = 999
        };
        var secondMessage = new MaxiCodeStandardSecondMessage
        {
            Message = "Hello MaxiCode"
        };
        maxiCodeCodetext.SecondMessage = secondMessage;

        // --------------------------------------------------------------------
        // Generate the MaxiCode barcode and save it as a PNG image.
        // --------------------------------------------------------------------
        using (var generator = new ComplexBarcodeGenerator(maxiCodeCodetext))
        {
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                File.WriteAllBytes(outputPath, ms.ToArray());
            }
        }

        // --------------------------------------------------------------------
        // Validate the barcode by decoding it and comparing each field.
        // (Aspose.BarCode does not provide a dedicated ISO/IEC 16023 validator;
        // round‑trip decoding serves as a practical compliance check.)
        // --------------------------------------------------------------------
        bool isValid = false;
        if (File.Exists(outputPath))
        {
            using (var reader = new BarCodeReader(outputPath, DecodeType.MaxiCode))
            {
                foreach (var result in reader.ReadBarCodes())
                {
                    // Determine the MaxiCode mode reported by the reader.
                    var mode = result.Extended.MaxiCode.Mode;

                    // Decode the complex codetext based on the detected mode.
                    var decoded = ComplexCodetextReader.TryDecodeMaxiCode(mode, result.CodeText);

                    // If the decoded data matches the original Mode 2 structure, compare fields.
                    if (decoded is MaxiCodeCodetextMode2 decodedMode2)
                    {
                        bool fieldsMatch = decodedMode2.PostalCode == maxiCodeCodetext.PostalCode &&
                                           decodedMode2.CountryCode == maxiCodeCodetext.CountryCode &&
                                           decodedMode2.ServiceCategory == maxiCodeCodetext.ServiceCategory &&
                                           decodedMode2.SecondMessage is MaxiCodeStandardSecondMessage decodedSecond &&
                                           decodedSecond.Message == secondMessage.Message;

                        isValid = fieldsMatch;
                    }
                }
            }
        }

        // Output the validation result.
        Console.WriteLine(isValid
            ? "MaxiCode barcode is valid (round‑trip fields match)."
            : "MaxiCode barcode validation failed.");
    }
}