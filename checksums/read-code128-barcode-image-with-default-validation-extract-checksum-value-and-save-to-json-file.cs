// Title: Read Code128 barcode, extract checksum, and save as JSON
// Description: Generates a Code128 barcode image, reads it using default checksum validation, extracts the checksum value, and writes the result to a JSON file.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition APIs, focusing on extracting checksum data from 1D barcodes. The example uses BarcodeGenerator for image creation, BarCodeReader for decoding, and accesses extended OneD properties to retrieve the checksum. Ideal for developers needing to validate or log barcode integrity in .NET applications.
// Prompt: Read a Code128 barcode image with default validation, extract checksum value, and save to a JSON file.
// Tags: code128, barcode, checksum, json, generation, recognition, aspose.barcode

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a Code128 barcode, reading it with default checksum validation,
/// extracting the checksum, and persisting the result as a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the barcode generation, reading, checksum extraction,
    /// and JSON serialization steps.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "Code128Sample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the barcode image and the output JSON file
        string imagePath = Path.Combine(tempFolder, "code128.png");
        string jsonPath = Path.Combine(tempFolder, "checksum.json");

        // -------------------------------------------------
        // Generate a Code128 barcode image
        // -------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Aspose1234"))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode as a PNG image
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was created successfully before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Barcode image not found: " + imagePath);
            return;
        }

        // -------------------------------------------------
        // Read the barcode with default checksum validation
        // -------------------------------------------------
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            // Explicitly set default checksum validation for clarity (already the default)
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;

            // Perform the barcode reading operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Ensure at least one barcode was detected
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Use the first detected result (the generated barcode)
            BarCodeResult result = results[0];

            // -------------------------------------------------
            // Extract checksum value from the extended OneD parameters
            // -------------------------------------------------
            var checksum = result.Extended.OneD.CheckSum;

            // -------------------------------------------------
            // Serialize the checksum to JSON and save to file
            // -------------------------------------------------
            var jsonObject = new { CheckSum = checksum };
            string json = JsonSerializer.Serialize(jsonObject, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonPath, json);

            Console.WriteLine("Checksum extracted and saved to: " + jsonPath);
        }
    }
}