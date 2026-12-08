// Title: Read Code128 barcode with checksum validation disabled and save decoded text
// Description: Generates a Code128 barcode image, reads it with checksum validation turned off, and writes the decoded text to a file.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition APIs. The example uses BarcodeGenerator to create a barcode, then BarCodeReader with DecodeType.Code128 to decode it. Typical scenarios include validating scanned barcodes where checksum verification is optional, such as legacy systems or custom validation workflows. Developers often need to generate barcodes, read them, control checksum settings, and persist results.
// Prompt: Read a Code128 barcode image with checksum validation Off and save decoded text to a file.
// Tags: code128, barcode, read, checksum, off, file, aspose.barcode, generation, recognition, txt

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that creates a Code128 barcode, reads it without checksum validation,
/// and saves the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for all generated files
        string tempFolder = Path.Combine(Path.GetTempPath(), "Code128Read_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the full path for the barcode image to be generated
        string barcodePath = Path.Combine(tempFolder, "code128.png");

        // Generate a Code128 barcode image with the text "Test123"
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Test123"))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            // Save the barcode as a PNG file
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image not found.");
            return;
        }

        // Define the output path for the decoded text file
        string outputPath = Path.Combine(tempFolder, "decoded.txt");

        // Set up the reader to decode Code128 barcodes
        BaseDecodeType decodeType = DecodeType.Code128;
        using (var reader = new BarCodeReader(barcodePath, decodeType))
        {
            // Disable checksum validation as required by the example
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Off;

            bool anyResult = false;
            // Iterate through all detected barcodes (expecting only one)
            foreach (var result in reader.ReadBarCodes())
            {
                anyResult = true;
                // Write the decoded text to the output file (empty string if null)
                File.WriteAllText(outputPath, result.CodeText ?? string.Empty);
                Console.WriteLine($"Decoded text saved to: {outputPath}");
                break; // Only need the first result
            }

            // Inform the user if no barcode was detected
            if (!anyResult)
            {
                Console.WriteLine("No barcode detected.");
            }
        }
    }
}