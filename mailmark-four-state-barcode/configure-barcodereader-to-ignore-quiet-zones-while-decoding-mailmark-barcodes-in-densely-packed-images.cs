// Title: Mailmark 2D Barcode Generation and Decoding with Quiet Zone Handling
// Description: Demonstrates generating a Mailmark 2D barcode image and decoding it while configuring the BarCodeReader to better handle quiet zones in densely packed images.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, focusing on complex barcode types such as Mailmark 2D. It showcases the use of ComplexBarcodeGenerator for creating Mailmark barcodes and BarCodeReader with quality settings for decoding. Developers working with postal and logistics solutions often need to generate Mailmark symbols and reliably read them from images where quiet zones may be minimal or crowded.
// Prompt: Configure BarCodeReader to ignore quiet zones while decoding Mailmark barcodes in densely packed images.
// Tags: mailmark, datamatrix, barcode generation, barcode recognition, quiet zones, aspose.barcode, complexbarcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating a Mailmark 2D barcode and decoding it while adjusting reader quality settings to handle quiet zones in dense images.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a Mailmark 2D barcode image, reads it with BarCodeReader, and outputs decoded fields.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "MailmarkDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the path for the generated Mailmark 2D barcode image
        string barcodePath = Path.Combine(tempFolder, "mailmark2d.png");

        // Prepare Mailmark 2D codetext with required fields
        var mailmark2d = new Mailmark2DCodetext
        {
            VersionID = "1",
            InformationTypeID = "0",
            Class = "1",
            RTSFlag = "0",
            SupplyChainID = 384224,
            ItemID = 16563762,
            DestinationPostCodeAndDPS = "EF61AH8T ",
            DataMatrixType = Mailmark2DType.Type_7,
            CustomerContent = "CUSTOM"
        };

        // Generate the barcode image using ComplexBarcodeGenerator
        using (var generator = new ComplexBarcodeGenerator(mailmark2d))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4; // Set module size
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to generate barcode image.");
            return;
        }

        // Initialize BarCodeReader to decode DataMatrix (Mailmark) barcodes
        // Adjust quality settings to improve detection in densely packed images where quiet zones may be minimal
        using (var reader = new BarCodeReader(barcodePath, DecodeType.DataMatrix))
        {
            reader.QualitySettings.Deconvolution = DeconvolutionMode.Fast;
            reader.QualitySettings.AllowIncorrectBarcodes = true;

            // Perform the recognition
            BarCodeResult[] results = reader.ReadBarCodes();

            if (results.Length == 0)
            {
                Console.WriteLine("No barcodes detected.");
                return;
            }

            // Iterate through detected barcodes and decode Mailmark-specific fields
            foreach (BarCodeResult result in results)
            {
                Mailmark2DCodetext decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (decoded == null)
                {
                    Console.WriteLine("Failed to decode Mailmark 2D codetext.");
                    continue;
                }

                Console.WriteLine($"VersionID: {decoded.VersionID}");
                Console.WriteLine($"InformationTypeID: {decoded.InformationTypeID}");
                Console.WriteLine($"Class: {decoded.Class}");
                Console.WriteLine($"RTSFlag: {decoded.RTSFlag}");
                Console.WriteLine($"SupplyChainID: {decoded.SupplyChainID}");
                Console.WriteLine($"ItemID: {decoded.ItemID}");
                Console.WriteLine($"DestinationPostCodeAndDPS: {decoded.DestinationPostCodeAndDPS}");
                Console.WriteLine($"CustomerContent: {decoded.CustomerContent}");
            }
        }

        // Cleanup temporary files (optional)
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program exit
        }
    }
}