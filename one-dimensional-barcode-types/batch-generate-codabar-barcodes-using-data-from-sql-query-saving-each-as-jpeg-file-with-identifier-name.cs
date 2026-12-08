// Title: Batch generate Codabar barcodes from simulated SQL data
// Description: Demonstrates generating a Codabar barcode for each record obtained from a database query and saving each image as a JPEG file with a name based on the record identifier.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Codabar to create barcodes in bulk. Typical scenarios include inventory labeling, asset tracking, and point‑of‑sale systems where developers need to produce multiple barcode images programmatically from data sources such as SQL databases.
// Prompt: Batch generate Codabar barcodes using data from a SQL query, saving each as a JPEG file with identifier name.
// Tags: codabar, barcode, batch, jpeg, aspose.barcode, generation, sql, file-output

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an example of batch‑generating Codabar barcodes from data that would normally come from a SQL query.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Simulates retrieving records from a database, creates a Codabar barcode for each,
    /// and saves the result as a JPEG file named after the record identifier.
    /// </summary>
    static void Main()
    {
        // Simulated result set of a SQL query: each tuple contains an identifier and the Codabar code text.
        List<(string Id, string CodeText)> records = new List<(string, string)>
        {
            ("Item001", "A12345B"),
            ("Item002", "C67890D"),
            ("Item003", "A112233B"),
            ("Item004", "C445566D"),
            ("Item005", "A777888B")
        };

        // Create a unique temporary folder to store the generated barcode images.
        string outputFolder = Path.Combine(Path.GetTempPath(), "CodabarBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Iterate over each record, generate a barcode, and save it as a JPEG file.
        foreach (var record in records)
        {
            // Build the full file path using the record identifier as the file name.
            string filePath = Path.Combine(outputFolder, record.Id + ".jpg");

            // Initialize the barcode generator with Codabar symbology and the specific code text.
            using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, record.CodeText))
            {
                // Optional: configure start/stop symbols if required.
                // generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.A;
                // generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.B;

                // Save the generated barcode image in JPEG format.
                generator.Save(filePath, BarCodeImageFormat.Jpeg);
            }

            // Output the location of the generated barcode for verification.
            Console.WriteLine($"Generated barcode for {record.Id} at {filePath}");
        }

        // Indicate that the batch process has finished.
        Console.WriteLine("Batch generation completed.");
    }
}