// Title: Read Code93 barcode without checksum validation and export checksum to JSON
// Description: Demonstrates generating a Code93 barcode, reading it with checksum validation disabled, extracting the checksum value, and saving the data to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, showcasing how to create a barcode image using BarcodeGenerator, read it with BarCodeReader, and access extended barcode metadata such as the checksum via BarCodeResult. Typical use cases include validating scanned data, extracting checksum information for downstream processing, and persisting results in common formats like JSON. Developers working with barcode symbologies often need to control checksum validation and serialize scan results for integration with other systems.
// Prompt: Read a Code93 barcode image with checksum validation Off, record checksum from BarCodeResult.Extended.OneD.CheckSum, save to JSON file.
// Tags: code93, barcode, checksum, json, aspose.barcode, generation, recognition

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates a Code93 barcode, reads it without checksum validation,
/// extracts the checksum, and writes the results to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "Code93Sample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the barcode image and the JSON output
        string barcodePath = Path.Combine(tempFolder, "code93.png");
        string jsonPath = Path.Combine(tempFolder, "result.json");

        // Generate a Code93 barcode image and save it as PNG
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code93, "123456789"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image not found: " + barcodePath);
            return;
        }

        // Read the barcode with checksum validation turned off and collect checksum data
        var results = new List<ChecksumInfo>();
        using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.Code93))
        {
            // Disable checksum validation to allow reading even if the checksum is incorrect or not required
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Off;

            // Iterate through all detected barcodes (single in this case)
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                var info = new ChecksumInfo
                {
                    CodeText = result.CodeText,
                    // Retrieve the checksum value from the extended One‑Dimensional barcode data
                    CheckSum = result.Extended.OneD.CheckSum
                };
                results.Add(info);
            }
        }

        // Serialize the collected checksum information to a formatted JSON string
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(results, jsonOptions);
        File.WriteAllText(jsonPath, json);

        Console.WriteLine("Checksum data saved to: " + jsonPath);
    }
}

/// <summary>
/// Simple DTO for holding barcode text and its associated checksum.
/// </summary>
class ChecksumInfo
{
    public string CodeText { get; set; }
    public string CheckSum { get; set; }
}