// Title: Batch barcode generation from identifiers and saving as JPEG
// Description: Demonstrates how to generate Code128 barcodes for a list of identifiers (simulating database records) and save each as a JPEG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical use cases include bulk creation of product labels, inventory tags, or any scenario where identifiers from a data source need visual representation as barcodes. Developers often need to loop through data, configure generator settings, and store images in a file system.
// Prompt: Batch generate barcodes from a database query, using each record’s identifier as CodeText and saving as JPEG.
// Tags: code128, barcode generation, batch processing, jpeg output, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates batch generation of Code128 barcodes from a collection of identifiers
/// and saves each barcode as a JPEG file in a temporary folder.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Simulates retrieving identifiers, creates a temporary
    /// output directory, generates a barcode for each identifier, and writes status messages to the console.
    /// </summary>
    static void Main(string[] args)
    {
        // Simulated database records: each record has an identifier to be used as CodeText.
        List<string> identifiers = new List<string>
        {
            "ID001",
            "ID002",
            "ID003",
            "ID004",
            "ID005"
        };

        // In a real scenario, replace the above list with a database query that retrieves identifiers.
        // Example (not executed here):
        // using (var connection = new SqlConnection(connectionString))
        // {
        //     connection.Open();
        //     var command = new SqlCommand("SELECT Identifier FROM MyTable", connection);
        //     using (var reader = command.ExecuteReader())
        //     {
        //         while (reader.Read())
        //         {
        //             identifiers.Add(reader.GetString(0));
        //         }
        //     }
        // }

        // Create a unique temporary folder for the generated barcode images.
        string outputFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        Console.WriteLine("Generating barcodes in folder: " + outputFolder);

        // Generate a barcode for each identifier and save as JPEG.
        for (int i = 0; i < identifiers.Count; i++)
        {
            string codeText = identifiers[i];
            string fileName = $"Barcode_{i + 1}_{codeText}.jpg";
            string filePath = Path.Combine(outputFolder, fileName);

            // Initialize the barcode generator with Code128 symbology and the current identifier.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Optional: adjust resolution or other parameters if needed.
                // generator.Parameters.Resolution = 72f;
                // generator.Parameters.UseAntiAlias = false;

                // Save the generated barcode image as JPEG.
                generator.Save(filePath, BarCodeImageFormat.Jpeg);
            }

            Console.WriteLine($"Saved barcode for '{codeText}' to '{filePath}'.");
        }

        Console.WriteLine("Barcode generation completed.");
    }
}