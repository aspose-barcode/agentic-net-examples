// Title: Read Code128 PNG, strip FNC symbols, enforce checksum, and save result
// Description: Demonstrates reading a PNG image that contains a Code128 barcode, removing any FNC symbols, enforcing checksum validation, and writing the cleaned text together with recognition confidence to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category. It showcases the BarCodeReader class with StripFNC and ChecksumValidation settings, typical for scenarios where clean, validated barcode data is required—such as inventory systems, shipping labels, or point‑of‑sale applications. Developers often need to generate barcodes, read them from images, and extract reliable text while handling special symbols and checksum rules.
// Prompt: Read a PNG Code128 barcode, strip FNC symbols, enforce checksum validation, and save cleaned text with recognition confidence.
// Tags: code128, barcode, reading, fnc, checksum, png, aspose.barcode, result-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Sample program that generates a Code128 barcode, reads it back with
/// FNC stripping and checksum validation enabled, and writes the cleaned
/// result and confidence to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the generated barcode image and the output text file
        string imagePath = Path.Combine(tempFolder, "code128.png");
        string resultPath = Path.Combine(tempFolder, "result.txt");

        // Generate a Code128 barcode image with sample text "Aspose123"
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Aspose123"))
        {
            // Set the X‑dimension (module width) to 2 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            // Save the barcode as a PNG file
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Barcode image not found.");
            return;
        }

        // Configure the reader to decode Code128 barcodes
        BaseDecodeType decodeType = DecodeType.Code128;
        using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
        {
            // Enable stripping of FNC symbols and enforce checksum validation
            reader.BarcodeSettings.StripFNC = true;
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On;

            // Read all barcodes found in the image
            BarCodeResult[] results = reader.ReadBarCodes();
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Use the first detected barcode result
            BarCodeResult result = results[0];
            string output = $"CodeText: {result.CodeText}{Environment.NewLine}" +
                            $"Confidence: {result.Confidence}{Environment.NewLine}" +
                            $"ReadingQuality: {result.ReadingQuality}{Environment.NewLine}";

            // Write the cleaned text and confidence information to the result file
            File.WriteAllText(resultPath, output);
            Console.WriteLine("Recognition result saved to: " + resultPath);
            Console.WriteLine(output);
        }
    }
}