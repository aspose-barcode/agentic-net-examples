// Title: Generate QR Code and Store as BLOB in SQL Server
// Description: Demonstrates generating a QR Code barcode using Aspose.BarCode, converting it to a PNG byte array, and illustrating how to store the image bytes as a BLOB in a SQL Server database.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and data persistence category. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to create QR Code images, then shows typical patterns for persisting binary data (BLOB) to SQL Server using ADO.NET. Developers working with barcode creation, image handling, and database storage will find this pattern useful for integrating barcode images into their data models.
// Prompt: Generate QR Code barcode and store it in SQL Server database as BLOB column.
// Tags: qr code, barcode generation, sql server, blob, aspose.barcode, png, image, storage

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a QR Code barcode and illustrates how to store it as a BLOB in SQL Server.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR Code, converts it to a PNG byte array,
    /// saves the bytes locally (as a stand‑in for a database BLOB), and provides commented‑out code
    /// that demonstrates how to insert the bytes into a SQL Server table.
    /// </summary>
    static void Main()
    {
        // Define the text to encode in the QR Code.
        string qrText = "https://example.com";

        // Generate the QR Code and capture the image bytes in PNG format.
        byte[] barcodeBytes;
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, qrText))
        {
            // Optional: customize the QR Code appearance.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;               // Size of a single module.
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH; // Highest error correction.

            // Save the generated barcode to a memory stream in PNG format.
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                barcodeBytes = ms.ToArray(); // Extract the byte array.
            }
        }

        // Store the barcode bytes locally as a binary file (simulating a BLOB column).
        string outputPath = Path.Combine(Path.GetTempPath(), "qr_blob.bin");
        File.WriteAllBytes(outputPath, barcodeBytes);
        Console.WriteLine($"QR code image saved as binary file: {outputPath}");

        // -----------------------------------------------------------------
        // Real SQL Server storage (requires System.Data.SqlClient package):
        // -----------------------------------------------------------------
        // string connectionString = "Data Source=SERVER;Initial Catalog=Database;Integrated Security=True;";
        // using (var connection = new System.Data.SqlClient.SqlConnection(connectionString))
        // {
        //     connection.Open();
        //     string insertSql = "INSERT INTO Barcodes (CodeText, Symbology, ImageBlob) VALUES (@code, @sym, @blob)";
        //     using (var command = new System.Data.SqlClient.SqlCommand(insertSql, connection))
        //     {
        //         command.Parameters.AddWithValue("@code", qrText);
        //         command.Parameters.AddWithValue("@sym", "QR");
        //         command.Parameters.Add("@blob", System.Data.SqlDbType.VarBinary, barcodeBytes.Length).Value = barcodeBytes;
        //         command.ExecuteNonQuery();
        //     }
        // }
        // Note: The above code is commented out because the required SQL client library
        // may not be available in the snippet runner environment.
    }
}