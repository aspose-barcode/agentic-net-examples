// Title: Render GS1 Code 128 barcode and store image bytes
// Description: Demonstrates generating a GS1 Code 128 barcode, extracting the PNG image bytes, and persisting them (simulated) to a database column.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.GS1Code128 to create barcodes. Typical use cases include encoding product identifiers for retail, logistics, and inventory systems where GS1 standards are required. Developers often need to render barcodes as images, retrieve raw byte data, and store it in databases for later retrieval or printing.
// Prompt: Render a GS1 Code 128 barcode, retrieve image bytes, and store them in a database column.
// Tags: gs1, code128, barcode, generation, image-bytes, database, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Code 128 barcode, obtains the PNG image bytes,
/// and demonstrates how those bytes could be stored in a database column.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, extracts image bytes,
    /// and writes the image to a temporary file for verification.
    /// </summary>
    static void Main()
    {
        // Define the GS1 Code 128 barcode text (example GTIN with AI (01))
        string codeText = "(01)12345678901231";

        // Generate the barcode and capture the PNG image bytes in memory
        byte[] imageBytes;
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1Code128, codeText))
        {
            using (var ms = new MemoryStream())
            {
                // Save the generated barcode to the memory stream in PNG format
                generator.Save(ms, BarCodeImageFormat.Png);
                // Convert the stream contents to a byte array
                imageBytes = ms.ToArray();
            }
        }

        // ----------------------------------------------------------------------
        // Simulated storage of image bytes in a database column.
        // In a production scenario you would open a SqlConnection, create a
        // parameterized INSERT/UPDATE command, and assign the byte array to a
        // varbinary column. The code below is commented out to keep the example
        // self‑contained.
        // ----------------------------------------------------------------------
        /*
        using (var connection = new SqlConnection("your_connection_string"))
        {
            connection.Open();
            using (var command = new SqlCommand("INSERT INTO Barcodes (ImageData) VALUES (@Image)", connection))
            {
                command.Parameters.Add("@Image", SqlDbType.VarBinary, imageBytes.Length).Value = imageBytes;
                command.ExecuteNonQuery();
            }
        }
        */

        // For demonstration purposes, write the image bytes to a temporary PNG file
        string outputPath = Path.Combine(Path.GetTempPath(), "gs1code128.png");
        File.WriteAllBytes(outputPath, imageBytes);

        // Output the location and size of the generated image
        Console.WriteLine($"Barcode image saved to: {outputPath}");
        Console.WriteLine($"Image byte size: {imageBytes.Length}");
    }
}