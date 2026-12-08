// Title: Decode Swiss Post Parcel International Barcode and Verify Checksum Correction
// Description: Generates a Swiss Post Parcel International barcode with an incorrect checksum, saves it as a BMP image, then decodes it to demonstrate automatic checksum correction using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating postal barcodes and BarCodeReader for decoding them. Developers working with postal systems often need to generate barcodes, validate them, and handle checksum errors; this snippet illustrates those common tasks and the key API classes involved.
// Prompt: Decode a Swiss Post Parcel international barcode from a BMP image and verify checksum correction.
// Tags: swisspost, parcel, international, barcode, decode, checksum, generation, recognition, bmp, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a Swiss Post Parcel International barcode with an incorrect checksum,
/// saving it as a BMP image, and then decoding it to verify automatic checksum correction.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes barcode generation, saves the image, and performs decoding.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a temporary folder for the barcode image
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "SwissPostDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "SwissPostInternationalWrongChecksum.bmp");

        // --------------------------------------------------------------------
        // Generate a Swiss Post International barcode with an erroneous checksum
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "RM999605017CH"))
        {
            // Set barcode dimensions
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.BarHeight.Pixels = 40f;

            // Save the barcode as a BMP image
            generator.Save(imagePath, BarCodeImageFormat.Bmp);
        }

        // Verify that the image was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // --------------------------------------------------------------------
        // Decode the barcode and verify that the checksum is corrected automatically
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(imagePath, DecodeType.SwissPostParcel))
        {
            var results = reader.ReadBarCodes();

            // Ensure at least one barcode was detected
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Retrieve the decoded text
            string decodedText = results[0].CodeText;
            Console.WriteLine($"Decoded barcode: {decodedText}");

            // Expected corrected value (checksum fixed)
            string expectedCorrect = "RM999605013CH";

            // Compare decoded text with the expected corrected value
            if (decodedText == expectedCorrect)
            {
                Console.WriteLine("Checksum corrected successfully.");
            }
            else
            {
                Console.WriteLine($"Checksum correction failed. Expected: {expectedCorrect}");
            }
        }
    }
}