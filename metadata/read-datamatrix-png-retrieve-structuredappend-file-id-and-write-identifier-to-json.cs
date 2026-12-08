// Title: Read DataMatrix barcode, extract StructuredAppend file ID, and output to JSON
// Description: Demonstrates generating a DataMatrix barcode with Structured Append metadata, reading the barcode to retrieve the StructuredAppendFileId, and writing that identifier to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, showcasing how to use BarcodeGenerator for creating DataMatrix symbols with Structured Append properties and BarCodeReader for extracting extended data. Developers often need to embed and later retrieve metadata such as file identifiers in barcodes for batch processing or document tracking. The code illustrates typical use of EncodeTypes, DecodeType, and the Extended.DataMatrix properties, useful for applications that require barcode‑based data linking.
// Prompt: Read the DataMatrix PNG, retrieve StructuredAppend file ID and write identifier to JSON.
// Tags: datamatrix, structuredappend, json, generation, recognition, aspose.barcode

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a DataMatrix barcode with Structured Append metadata,
/// reading the barcode to obtain the StructuredAppendFileId, and writing the identifier to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary folder, generates a barcode image,
    /// reads the StructuredAppendFileId, and saves it as JSON.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "DataMatrixSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the generated PNG image and the output JSON file
        string imagePath = Path.Combine(tempFolder, "sample.png");
        string jsonPath = Path.Combine(tempFolder, "output.json");

        // Generate a DataMatrix barcode that includes Structured Append metadata
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4f;                     // Set module size
            generator.Parameters.Barcode.DataMatrix.StructuredAppendBarcodesCount = 4; // Total number of barcodes in the sequence
            generator.Parameters.Barcode.DataMatrix.StructuredAppendBarcodeId = 2;    // Position of this barcode in the sequence
            generator.Parameters.Barcode.DataMatrix.StructuredAppendFileId = 4321;    // Identifier to be stored in the barcode
            generator.Save(imagePath, BarCodeImageFormat.Png);                       // Save the barcode as PNG
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create the barcode image.");
            return;
        }

        // Read the barcode image and extract the StructuredAppendFileId value
        int? fileId = null;
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                fileId = result.Extended.DataMatrix.StructuredAppendFileId; // Retrieve the file ID from extended data
                break; // Assuming only one barcode is present in the image
            }
        }

        // Ensure the file ID was found; otherwise, report the issue
        if (fileId == null)
        {
            Console.WriteLine("StructuredAppendFileId not found in the barcode.");
            return;
        }

        // Create a JSON object containing the extracted file ID
        var jsonObject = new { StructuredAppendFileId = fileId.Value };
        string jsonContent = JsonSerializer.Serialize(
            jsonObject,
            new JsonSerializerOptions { WriteIndented = true });

        // Write the JSON content to the output file
        File.WriteAllText(jsonPath, jsonContent);

        // Output the results to the console for verification
        Console.WriteLine($"StructuredAppendFileId: {fileId.Value}");
        Console.WriteLine($"JSON written to: {jsonPath}");
    }
}