// Title: Read Code39 barcode with checksum validation and save checksum to file
// Description: Demonstrates generating a Code39 barcode with checksum enabled, reading it back with checksum validation, extracting the checksum value, and writing it to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows how to use BarcodeGenerator to create a barcode, BarCodeReader with ChecksumValidation to verify the barcode, and access the checksum via BarCodeResult.Extended.OneD.CheckSum. Developers working with one‑dimensional symbologies often need to enable checksum generation, validate it during scanning, and persist the checksum for further processing.
// Prompt: Read a Code39 barcode image with checksum validation On, retrieve checksum from BarCodeResult.Extended.OneD.CheckSum, and save to text file.
// Tags: code39, checksum, barcode generation, barcode recognition, one-dimensional, text file, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code39 barcode with checksum enabled,
/// reads the barcode with checksum validation, extracts the checksum,
/// and writes it to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, reading, and checksum export.
    /// </summary>
    static void Main()
    {
        // Paths for the generated barcode image and the output checksum file
        string imagePath = "code39.png";
        string outputPath = "checksum.txt";

        // ------------------------------------------------------------
        // Generate a Code39 barcode with checksum enabled
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "123456"))
        {
            // Enable checksum generation for the barcode
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Save the barcode as a PNG image
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // ------------------------------------------------------------
        // Read the barcode image with checksum validation turned on
        // ------------------------------------------------------------
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code39))
        {
            // Instruct the reader to validate the checksum during decoding
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On;

            // Iterate through detected barcodes (expecting only one)
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Retrieve the checksum value from the extended result data
                string checksum = result.Extended.OneD.CheckSum;

                // Write the checksum to the output text file (overwrite if exists)
                using (var writer = new StreamWriter(outputPath, false))
                {
                    writer.WriteLine(checksum);
                }

                // Exit after processing the first barcode
                break;
            }
        }
    }
}