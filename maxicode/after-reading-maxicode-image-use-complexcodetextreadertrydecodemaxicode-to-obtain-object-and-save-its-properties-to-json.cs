// Title: Decode MaxiCode barcode and export details to JSON
// Description: Demonstrates reading a MaxiCode image, extracting complex codetext using ComplexCodetextReader, and saving the decoded properties to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on complex barcode types such as MaxiCode. It showcases the use of BarCodeReader with DecodeType.MaxiCode, the ComplexCodetextReader for detailed decoding, and System.Text.Json for serialization. Developers working with logistics, shipping labels, or any application that processes MaxiCode symbology can use this pattern to programmatically extract structured data.
// Prompt: After reading a MaxiCode image, use ComplexCodetextReader.TryDecodeMaxiCode to obtain object and save its properties to a JSON file.
// Tags: maxicode, barcode, decoding, json, aspose.barcode, complexcodetextreader, serialization

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Reads a MaxiCode image, decodes its complex codetext, and writes the results to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs image validation, barcode reading, complex decoding, and JSON serialization.
    /// </summary>
    static void Main()
    {
        // Path to the source MaxiCode image file.
        string imagePath = "maxicode.png";

        // Destination path for the JSON output containing decoded data.
        string jsonPath = "maxicode_output.json";

        // Verify that the image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Collection to hold decoded MaxiCode objects (could be multiple per image).
        var decodedObjects = new List<object>();

        // Initialize the barcode reader for MaxiCode symbology.
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.MaxiCode))
        {
            // Iterate through all detected barcodes in the image.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Retrieve the MaxiCode mode from the extended result parameters.
                var mode = result.Extended.MaxiCode.Mode;

                // Attempt to decode the complex MaxiCode codetext using the mode and raw text.
                MaxiCodeCodetext complexCodetext = ComplexCodetextReader.TryDecodeMaxiCode(mode, result.CodeText);

                // If decoding succeeded, add the resulting object to the collection.
                if (complexCodetext != null)
                {
                    decodedObjects.Add(complexCodetext);
                }
            }
        }

        // Configure JSON serialization options for readable formatting.
        var options = new JsonSerializerOptions { WriteIndented = true };

        // Serialize the list of decoded objects to a JSON string.
        string json = JsonSerializer.Serialize(decodedObjects, options);

        // Write the JSON output to the specified file.
        File.WriteAllText(jsonPath, json);

        // Inform the user that the operation completed successfully.
        Console.WriteLine($"Decoded data saved to {jsonPath}");
    }
}