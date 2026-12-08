// Title: Decode MaxiCode barcode while ignoring checksum errors
// Description: Demonstrates generating a MaxiCode barcode and reading it with checksum validation disabled to tolerate errors in noisy images.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of ComplexBarcodeGenerator for creating MaxiCode symbols and BarCodeReader for decoding them. Developers often need to handle noisy scans or damaged barcodes, so disabling checksum validation and allowing incorrect barcodes are common techniques for robust reading.
// Prompt: Configure BarcodeReader to ignore checksum errors while decoding MaxiCode barcodes in a high‑noise environment.
// Tags: maxicode, checksum, barcodereader, barcodegeneration, error-tolerance, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Generates a MaxiCode barcode, then reads it while ignoring checksum errors.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a temporary MaxiCode image, decodes it with checksum validation turned off,
    /// and cleans up the temporary file.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a temporary file path for the generated MaxiCode image
        // --------------------------------------------------------------------
        string imagePath = Path.Combine(Path.GetTempPath(), "maxicode_sample.png");

        // --------------------------------------------------------------------
        // Create a MaxiCode codetext (Mode 2) with a simple second message
        // --------------------------------------------------------------------
        var secondMessage = new MaxiCodeStandardSecondMessage
        {
            Message = "Sample"
        };

        var maxiCodeCodetext = new MaxiCodeCodetextMode2
        {
            PostalCode = "524032140", // 9‑digit numeric postal code required for Mode 2
            CountryCode = 56,
            ServiceCategory = 999,
            SecondMessage = secondMessage
        };

        // --------------------------------------------------------------------
        // Generate the MaxiCode barcode image and save it as PNG
        // --------------------------------------------------------------------
        using (var generator = new ComplexBarcodeGenerator(maxiCodeCodetext))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Verify the image was created successfully
        // --------------------------------------------------------------------
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to generate the MaxiCode image.");
            return;
        }

        // --------------------------------------------------------------------
        // Read the MaxiCode barcode while ignoring checksum errors
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(imagePath, DecodeType.MaxiCode))
        {
            // Disable checksum validation to ignore checksum errors
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Off;

            // Allow reading of potentially incorrect barcodes in noisy images
            reader.QualitySettings.AllowIncorrectBarcodes = true;

            // Perform the decoding operation
            var results = reader.ReadBarCodes();

            // Output the decoding results
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
            }
            else
            {
                foreach (var result in results)
                {
                    Console.WriteLine($"Decoded CodeText: {result.CodeText}");
                }
            }
        }

        // --------------------------------------------------------------------
        // Clean up the temporary image file
        // --------------------------------------------------------------------
        try
        {
            File.Delete(imagePath);
        }
        catch
        {
            // Ignore any cleanup errors
        }
    }
}