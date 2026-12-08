// Title: Generate and Decode a Mailmark 2D Barcode with Aspose.BarCode
// Description: Demonstrates creating a Mailmark2DCodetext, configuring its fields, generating a DataMatrix barcode image, and decoding it back to verify the encoded data.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation and recognition category. It showcases the use of ComplexBarcodeGenerator, Mailmark2DCodetext, and BarCodeReader classes to work with Mailmark 2D symbology, a specialized DataMatrix format for postal services. Developers often need to generate such barcodes for mailing automation and later validate them through decoding.
// Prompt: Create a Mailmark2DCodetext instance and assign routing, service, and customer data values.
// Tags: mailmark2d, datamatrix, barcode generation, barcode recognition, complexbarcode, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a Mailmark 2D barcode, saves it as an image,
/// and then reads the barcode back to verify the encoded fields.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, saving, and decoding.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // Prepare a temporary output directory for the generated image
        // ------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "Mailmark2DExample");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // ------------------------------------------------------------
        // Create and populate a Mailmark2DCodetext instance
        // ------------------------------------------------------------
        Mailmark2DCodetext mailmark = new Mailmark2DCodetext
        {
            UPUCountryID = "JGB ",
            InformationTypeID = "0",
            VersionID = "1",
            Class = "1",
            RTSFlag = "0",
            SupplyChainID = 384224,
            ItemID = 16563762,
            DestinationPostCodeAndDPS = "EF61AH8T ",
            ReturnToSenderPostCode = " QWE2 ",
            CustomerContent = "CUST01",
            CustomerContentEncodeMode = DataMatrixEncodeMode.C40,
            DataMatrixType = Mailmark2DType.Type_7
        };

        // ------------------------------------------------------------
        // Generate the barcode image using ComplexBarcodeGenerator
        // ------------------------------------------------------------
        string barcodePath = Path.Combine(outputDir, "Mailmark2D.png");
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Set the X-dimension (module size) to 4 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // ------------------------------------------------------------
        // Output information about the generated barcode
        // ------------------------------------------------------------
        Console.WriteLine($"Barcode saved to: {barcodePath}");
        Console.WriteLine("Constructed codetext:");
        Console.WriteLine(mailmark.GetConstructedCodetext());

        // ------------------------------------------------------------
        // Read and decode the generated barcode to verify its contents
        // ------------------------------------------------------------
        if (File.Exists(barcodePath))
        {
            using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.DataMatrix))
            {
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    Mailmark2DCodetext decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                    if (decoded != null)
                    {
                        Console.WriteLine("Decoded Mailmark2D fields:");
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
                    }
                }
            }
        }
        else
        {
            Console.WriteLine("Barcode file not found; cannot perform decoding.");
        }
    }
}