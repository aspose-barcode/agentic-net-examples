// Title: Read Code11 barcode and save checksum to a text file
// Description: Demonstrates how to read a Code11 barcode image using Aspose.BarCode, retrieve its computed checksum with default validation, and write the checksum value to a plain‑text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader, DecodeType, and checksum handling. Typical scenarios include validating scanned barcodes, extracting checksum data for further processing, and persisting results in files or databases. Developers working with one‑dimensional symbologies often need to read barcodes, verify checksums, and store the outcomes in files or databases.
// Prompt: Read a Code11 barcode image with default validation and save the computed checksum to a plain text file.
// Tags: code11, barcode, checksum, read, text file, aspose.barcode, recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program that generates (if missing) a Code11 barcode image, reads it, extracts the checksum, and saves the checksum to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Performs barcode generation (if needed), reads the barcode, extracts the checksum, and writes it to a file.
    /// </summary>
    static void Main()
    {
        // Determine file paths for the barcode image and the output checksum file
        string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "Code11.png");
        string checksumFilePath = Path.Combine(Directory.GetCurrentDirectory(), "checksum.txt");

        // Generate a sample Code11 barcode image if it does not already exist
        if (!File.Exists(imagePath))
        {
            using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.Code11, "123456"))
            {
                // Set the X‑dimension (module width) to 2 pixels for better readability
                gen.Parameters.Barcode.XDimension.Pixels = 2;
                // Save the generated barcode as a PNG file
                gen.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // Verify that the barcode image is present before attempting to read it
        if (File.Exists(imagePath))
        {
            // Initialize the reader for Code11 symbology
            using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Code11))
            {
                // Use default checksum validation (no explicit enforcement)
                reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;
                bool checksumWritten = false;

                // Iterate through detected barcodes (expecting only one)
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Retrieve the checksum from the OneD extended parameters
                    var checksum = result.Extended.OneD.CheckSum;
                    // Write the checksum value to the output text file
                    File.WriteAllText(checksumFilePath, checksum.ToString());
                    Console.WriteLine($"Checksum {checksum} saved to {checksumFilePath}");
                    checksumWritten = true;
                    break; // Process only the first detected barcode
                }

                // Inform the user if no barcode was found in the image
                if (!checksumWritten)
                {
                    Console.WriteLine("No barcode detected in the image.");
                }
            }
        }
        else
        {
            // Notify that the expected barcode image file is missing
            Console.WriteLine($"Barcode image not found at path: {imagePath}");
        }
    }
}