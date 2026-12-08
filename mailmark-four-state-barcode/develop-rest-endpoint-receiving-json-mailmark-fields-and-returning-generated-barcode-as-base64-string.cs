// Title: Generate Mailmark 2D barcode and return as Base64 string
// Description: Demonstrates creating a Mailmark 2D barcode from JSON input and encoding the image to Base64.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It shows how to use Mailmark2DCodetext, ComplexBarcodeGenerator, and related classes to build Mailmark 2D barcodes, a common requirement for postal services and logistics applications. Developers often need to convert barcode images to Base64 for web APIs or storage.
// Prompt: Develop a REST endpoint receiving JSON Mailmark fields and returning the generated barcode as Base64 string.
// Tags: mailmark, 2d barcode, complex barcode, base64, aspnet, aspose.barcode, json, serialization

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Mailmark 2D barcode from a JSON payload
/// and returning the image as a Base64‑encoded string.
/// </summary>
class Program
{
    /// <summary>
    /// DTO matching the expected JSON structure for Mailmark 2D fields.
    /// </summary>
    private class Mailmark2DRequest
    {
        public string UPUCountryID { get; set; }
        public string InformationTypeID { get; set; }
        public string VersionID { get; set; }
        public string Class { get; set; }
        public int SupplyChainID { get; set; }
        public int ItemID { get; set; }
        public string DestinationPostCodeAndDPS { get; set; }
        public string RTSFlag { get; set; }
        public string ReturnToSenderPostCode { get; set; }
        public string CustomerContent { get; set; }
        public string DataMatrixType { get; set; } // e.g., "Type_7"
    }

    /// <summary>
    /// Entry point of the console application.
    /// Simulates a REST request by deserializing a hard‑coded JSON payload,
    /// generating a Mailmark 2D barcode, and outputting the Base64 string.
    /// </summary>
    static void Main()
    {
        // Simulated JSON payload representing a Mailmark 2D request.
        string jsonPayload = @"
        {
            ""UPUCountryID"": ""JGB "",
            ""InformationTypeID"": ""0"",
            ""VersionID"": ""1"",
            ""Class"": ""1"",
            ""SupplyChainID"": 123,
            ""ItemID"": 1234,
            ""DestinationPostCodeAndDPS"": ""EF61AH8T "",
            ""RTSFlag"": ""0"",
            ""ReturnToSenderPostCode"": "" QWE2 "",
            ""CustomerContent"": ""CUSTOM"",
            ""DataMatrixType"": ""Type_7""
        }";

        // Deserialize JSON into the request DTO.
        Mailmark2DRequest request;
        try
        {
            request = JsonSerializer.Deserialize<Mailmark2DRequest>(jsonPayload);
            if (request == null)
                throw new ArgumentException("Deserialized request is null.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to parse JSON payload: {ex.Message}");
            return;
        }

        // Populate the Mailmark2DCodetext object with request data.
        var mailmark2D = new Mailmark2DCodetext
        {
            UPUCountryID = request.UPUCountryID,
            InformationTypeID = request.InformationTypeID,
            VersionID = request.VersionID,
            Class = request.Class,
            SupplyChainID = request.SupplyChainID,
            ItemID = request.ItemID,
            DestinationPostCodeAndDPS = request.DestinationPostCodeAndDPS,
            RTSFlag = request.RTSFlag,
            ReturnToSenderPostCode = request.ReturnToSenderPostCode,
            CustomerContent = request.CustomerContent
        };

        // Resolve the DataMatrix type enum value from the string provided in JSON.
        try
        {
            var field = typeof(Mailmark2DType).GetField(request.DataMatrixType);
            if (field == null)
                throw new ArgumentException($"Unknown DataMatrixType: {request.DataMatrixType}");
            mailmark2D.DataMatrixType = (Mailmark2DType)field.GetValue(null);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to set DataMatrixType: {ex.Message}");
            return;
        }

        // Generate the barcode image and convert it to a Base64 string.
        string base64Barcode;
        using (var generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            // Optional: adjust module size for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                base64Barcode = Convert.ToBase64String(ms.ToArray());
            }
        }

        // Output the Base64‑encoded barcode image.
        Console.WriteLine(base64Barcode);
    }
}