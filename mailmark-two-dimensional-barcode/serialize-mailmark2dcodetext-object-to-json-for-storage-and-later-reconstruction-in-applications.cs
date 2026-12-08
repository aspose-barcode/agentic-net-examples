// Title: Serialize Mailmark2DCodetext to JSON and Reconstruct
// Description: Demonstrates how to serialize a Mailmark2DCodetext object to JSON for storage and later deserialize it back to an object.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode operations category, showcasing JSON serialization of Mailmark2D code text. It uses key API classes such as Mailmark2DCodetext, DataMatrixEncodeMode, and Mailmark2DType. Typical use cases include persisting barcode data, transmitting it between services, or caching for later barcode generation. Developers working with advanced barcode symbologies often need to serialize configuration objects for storage, versioning, or debugging purposes.
// Prompt: Serialize a Mailmark2DCodetext object to JSON for storage and later reconstruction in applications.
// Tags: barcode, serialization, json, mailmark2d, aspose.barcode, complexbarcode

using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that serializes a <see cref="Mailmark2DCodetext"/> instance to JSON,
/// writes it to a temporary file, reads it back, and deserializes it to verify data integrity.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs creation, serialization, file I/O, and deserialization
    /// of a Mailmark2DCodetext object.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // ------------------------------------------------------------
        // 1. Create and populate a Mailmark2DCodetext instance
        // ------------------------------------------------------------
        var mailmark = new Mailmark2DCodetext
        {
            UPUCountryID = "JGB ",
            InformationTypeID = "0",
            VersionID = "1",
            Class = "1",
            SupplyChainID = 123,
            ItemID = 1234,
            DestinationPostCodeAndDPS = "EF61AH8T ",
            RTSFlag = "0",
            ReturnToSenderPostCode = " QWE2 ",
            CustomerContent = "CUSTOM",
            CustomerContentEncodeMode = DataMatrixEncodeMode.C40,
            DataMatrixType = Mailmark2DType.Type_7
        };

        // ------------------------------------------------------------
        // 2. Configure JSON serializer options (pretty print + enum as camelCase)
        // ------------------------------------------------------------
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
        };

        // ------------------------------------------------------------
        // 3. Serialize the object to a JSON string
        // ------------------------------------------------------------
        string json = JsonSerializer.Serialize(mailmark, options);

        // ------------------------------------------------------------
        // 4. Write the JSON to a temporary file for persistence
        // ------------------------------------------------------------
        string jsonPath = Path.Combine(Path.GetTempPath(), "mailmark2d.json");
        File.WriteAllText(jsonPath, json);
        Console.WriteLine($"Serialized JSON written to: {jsonPath}");

        // ------------------------------------------------------------
        // 5. Read the JSON back from the file and deserialize it
        // ------------------------------------------------------------
        string readJson = File.ReadAllText(jsonPath);
        var reconstructed = JsonSerializer.Deserialize<Mailmark2DCodetext>(readJson, options);

        // ------------------------------------------------------------
        // 6. Output selected fields to verify successful reconstruction
        // ------------------------------------------------------------
        if (reconstructed != null)
        {
            Console.WriteLine("Reconstructed Mailmark2DCodetext:");
            Console.WriteLine($"UPUCountryID: {reconstructed.UPUCountryID}");
            Console.WriteLine($"InformationTypeID: {reconstructed.InformationTypeID}");
            Console.WriteLine($"VersionID: {reconstructed.VersionID}");
            Console.WriteLine($"Class: {reconstructed.Class}");
            Console.WriteLine($"SupplyChainID: {reconstructed.SupplyChainID}");
            Console.WriteLine($"ItemID: {reconstructed.ItemID}");
            Console.WriteLine($"DestinationPostCodeAndDPS: {reconstructed.DestinationPostCodeAndDPS}");
            Console.WriteLine($"RTSFlag: {reconstructed.RTSFlag}");
            Console.WriteLine($"ReturnToSenderPostCode: {reconstructed.ReturnToSenderPostCode}");
            Console.WriteLine($"CustomerContent: {reconstructed.CustomerContent}");
            Console.WriteLine($"CustomerContentEncodeMode: {reconstructed.CustomerContentEncodeMode}");
            Console.WriteLine($"DataMatrixType: {reconstructed.DataMatrixType}");
        }
        else
        {
            Console.WriteLine("Failed to deserialize the JSON back into Mailmark2DCodetext.");
        }
    }
}