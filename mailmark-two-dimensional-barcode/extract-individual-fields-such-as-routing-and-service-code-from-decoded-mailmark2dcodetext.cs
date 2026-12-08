// Title: Extract fields from decoded Mailmark2D barcode
// Description: Demonstrates generating a Mailmark2D barcode, decoding it, and extracting individual data fields such as routing and service codes.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation and recognition category. It showcases the use of ComplexBarcodeGenerator to create a Mailmark2D barcode and BarCodeReader with DecodeType.DataMatrix to read and parse the codetext via ComplexCodetextReader. Developers working with postal automation, logistics, or any scenario requiring detailed Mailmark2D data extraction will find this pattern useful for generating, scanning, and handling specific fields like UPUCountryID, routing, and service information.
/// Prompt: Extract individual fields such as routing and service code from the decoded Mailmark2DCodetext.
// Tags: mailmark2d, datamatrix, barcode generation, barcode decoding, aspose.barcode, complex barcode, field extraction

using System;
using System.IO;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that creates a Mailmark2D barcode, decodes it, and prints each component field.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Mailmark2D barcode, reads it back, extracts individual fields, and cleans up the temporary image file.
    /// </summary>
    static void Main()
    {
        // Prepare temporary file path for the generated barcode image
        string tempPath = Path.GetTempPath();
        string imagePath = Path.Combine(tempPath, "Mailmark2D.png");

        // Create Mailmark2D codetext with sample data
        var mailmark2D = new Mailmark2DCodetext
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

        // Generate the barcode image using ComplexBarcodeGenerator
        using (var generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4; // Set module size
            generator.Save(imagePath, BarCodeImageFormat.Png);   // Save as PNG
        }

        // Read and decode the barcode from the saved image
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            foreach (var result in reader.ReadBarCodes())
            {
                // Attempt to parse the Mailmark2D codetext into its component fields
                var decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (decoded == null)
                {
                    Console.WriteLine("Failed to decode Mailmark2D codetext.");
                    continue;
                }

                // Output each extracted field to the console
                Console.WriteLine($"UPUCountryID: {decoded.UPUCountryID}");
                Console.WriteLine($"InformationTypeID: {decoded.InformationTypeID}");
                Console.WriteLine($"VersionID: {decoded.VersionID}");
                Console.WriteLine($"Class: {decoded.Class}");
                Console.WriteLine($"SupplyChainID: {decoded.SupplyChainID}");
                Console.WriteLine($"ItemID: {decoded.ItemID}");
                Console.WriteLine($"DestinationPostCodeAndDPS: {decoded.DestinationPostCodeAndDPS}");
                Console.WriteLine($"RTSFlag: {decoded.RTSFlag}");
                Console.WriteLine($"ReturnToSenderPostCode: {decoded.ReturnToSenderPostCode}");
                Console.WriteLine($"CustomerContent: {decoded.CustomerContent}");
                Console.WriteLine($"CustomerContentEncodeMode: {decoded.CustomerContentEncodeMode}");
                Console.WriteLine($"DataMatrixType: {decoded.DataMatrixType}");
            }
        }

        // Clean up the generated image file
        if (File.Exists(imagePath))
        {
            try
            {
                File.Delete(imagePath);
            }
            catch
            {
                // Ignore any cleanup errors
            }
        }
    }
}