// Title: Check 1D barcode checksum status for Code128 barcodes in a BMP image
// Description: Demonstrates how to read a Code128 barcode from a BMP file and determine whether its checksum is valid or invalid.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader and BarcodeSettings to validate checksum for 1D symbologies such as Code128. Developers often need to verify barcode integrity when processing scanned images, and this snippet shows how to toggle checksum validation on and off to detect valid and invalid barcodes.
// Prompt: Check 1D barcode checksum status for Code128 barcodes detected in a BMP file.
// Tags: code128, checksum, barcode, recognition, bmp, aspose.barcode, 1d, validation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that checks the checksum status of Code128 barcodes found in a BMP image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads a BMP file, attempts to decode Code128 barcodes with checksum validation enabled,
    /// and reports whether the checksum is valid, invalid, or if no barcode is found.
    /// </summary>
    static void Main()
    {
        // Build the full path to the BMP file that contains the Code128 barcode(s)
        string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "sample.bmp");

        // Verify that the file exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return;
        }

        // ------------------------------------------------------------
        // First attempt: read with checksum validation turned ON (default behavior)
        // ------------------------------------------------------------
        bool checksumValid = false;
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            // Enable checksum validation
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On;

            // Iterate through all detected barcodes
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"Detected Code128 barcode:");
                Console.WriteLine($"  CodeText: {result.CodeText}");
                // If we reach this point, the checksum was considered valid
                checksumValid = true;
            }
        }

        // If a barcode was found with a valid checksum, report and exit
        if (checksumValid)
        {
            Console.WriteLine("Checksum status: VALID");
            return;
        }

        // ------------------------------------------------------------
        // Second attempt: read with checksum validation turned OFF
        // This reveals barcodes that exist but have an invalid checksum
        // ------------------------------------------------------------
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            // Disable checksum validation
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Off;

            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"Detected Code128 barcode (checksum ignored):");
                Console.WriteLine($"  CodeText: {result.CodeText}");
                Console.WriteLine("Checksum status: INVALID");
                return;
            }
        }

        // No Code128 barcode was detected in the image
        Console.WriteLine("No Code128 barcode detected in the image.");
    }
}