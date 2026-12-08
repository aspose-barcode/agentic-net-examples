// Title: Generate Australian Post Barcode and Store as BLOB
// Description: Demonstrates creating an Australia Post postal barcode, converting it to PNG, and saving the image bytes as a binary BLOB.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use BarcodeGenerator with EncodeTypes.AustraliaPost, configure visual parameters, and obtain raw image data for storage. Typical use cases include generating postal barcodes for mailing systems and persisting them in databases (e.g., SQL Server varbinary columns). Developers often need to convert barcodes to byte arrays for BLOB storage or further processing.
// Prompt: Generate a postal barcode and store it as a BLOB in a SQL Server database table.
// Tags: australia post,postal barcode,blob,sql server,aspose.barcode,generation,png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates an Australian Post barcode,
/// converts it to a PNG image, and writes the image bytes to a BLOB file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and saves the image bytes.
    /// </summary>
    static void Main()
    {
        // Define sample Australian Post barcode text (FCC=11, DPID=00000000, no customer info)
        string codeText = "1100000000";

        // Create a BarcodeGenerator for the AustraliaPost symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, codeText))
        {
            // Optional: set encoding table for customer information
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.CTable;

            // Optional visual settings: black bars on white background
            generator.Parameters.Barcode.BarColor = Color.Black;
            generator.Parameters.BackColor = Color.White;

            // Render the barcode to a memory stream in PNG format
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                byte[] imageBytes = ms.ToArray(); // Obtain the raw PNG bytes

                // -----------------------------------------------------------------
                // Store the image bytes as a BLOB.
                // In a production scenario you would insert imageBytes into a
                // varbinary column using SqlConnection. The code below is
                // commented out because SqlClient may not be available in the runner.
                // -----------------------------------------------------------------
                /*
                using (var connection = new System.Data.SqlClient.SqlConnection("your-connection-string"))
                {
                    connection.Open();
                    using (var command = new System.Data.SqlClient.SqlCommand(
                        "INSERT INTO Barcodes (CodeText, Symbology, ImageBlob) VALUES (@code, @sym, @blob)", connection))
                    {
                        command.Parameters.AddWithValue("@code", codeText);
                        command.Parameters.AddWithValue("@sym", "AustraliaPost");
                        command.Parameters.Add("@blob", System.Data.SqlDbType.VarBinary, imageBytes.Length).Value = imageBytes;
                        command.ExecuteNonQuery();
                    }
                }
                */

                // For demonstration purposes, write the BLOB to a local file.
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "postal_barcode_blob.bin");
                File.WriteAllBytes(outputPath, imageBytes);
                Console.WriteLine($"Barcode image saved as BLOB to: {outputPath}");
            }
        }
    }
}