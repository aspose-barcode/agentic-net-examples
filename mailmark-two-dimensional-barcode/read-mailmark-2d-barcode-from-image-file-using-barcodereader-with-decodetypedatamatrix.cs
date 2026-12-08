// Title: Read Mailmark 2D barcode from image using BarCodeReader
// Description: Demonstrates how to load an image file, detect a DataMatrix barcode, and decode its Mailmark 2D codetext using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading and complex codetext decoding category. It shows usage of BarCodeReader with DecodeType.DataMatrix, ComplexCodetextReader, and Mailmark2DCodetext to extract structured postal information. Developers working with postal barcodes, such as Mailmark, often need to read images, identify DataMatrix symbols, and parse the detailed fields for logistics and tracking.
// Prompt: Read a Mailmark 2D barcode from an image file using BarCodeReader with DecodeType.DataMatrix.
// Tags: mailmark, datamatrix, barcode reading, complex codetext, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates reading a Mailmark 2D barcode from an image file and decoding its fields.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the image, reads DataMatrix barcodes, and extracts Mailmark 2D information.
    /// </summary>
    static void Main()
    {
        // Path to the image containing the Mailmark 2D barcode
        string imagePath = "Mailmark2D.png";

        // Verify that the image file exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return;
        }

        try
        {
            // Initialize BarCodeReader for DataMatrix decoding on the specified image
            using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
            {
                // Read all barcodes found in the image
                BarCodeResult[] results = reader.ReadBarCodes();

                // If no barcodes were detected, inform the user and exit
                if (results.Length == 0)
                {
                    Console.WriteLine("No barcode detected.");
                    return;
                }

                // Process each detected barcode result
                foreach (BarCodeResult result in results)
                {
                    // Attempt to decode the result's CodeText as a Mailmark 2D codetext
                    Mailmark2DCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                    if (mailmark == null)
                    {
                        Console.WriteLine("Failed to decode Mailmark 2D codetext.");
                        continue;
                    }

                    // Output the individual fields of the decoded Mailmark 2D data
                    Console.WriteLine($"UPUCountryID: {mailmark.UPUCountryID}");
                    Console.WriteLine($"InformationTypeID: {mailmark.InformationTypeID}");
                    Console.WriteLine($"VersionID: {mailmark.VersionID}");
                    Console.WriteLine($"Class: {mailmark.Class}");
                    Console.WriteLine($"SupplyChainID: {mailmark.SupplyChainID}");
                    Console.WriteLine($"ItemID: {mailmark.ItemID}");
                    Console.WriteLine($"DestinationPostCodeAndDPS: {mailmark.DestinationPostCodeAndDPS}");
                    Console.WriteLine($"RTSFlag: {mailmark.RTSFlag}");
                    Console.WriteLine($"ReturnToSenderPostCode: {mailmark.ReturnToSenderPostCode}");
                    Console.WriteLine($"CustomerContent: {mailmark.CustomerContent}");
                }
            }
        }
        catch (Exception ex)
        {
            // Report any exceptions that occur during barcode reading
            Console.WriteLine($"Error during barcode reading: {ex.Message}");
        }
    }
}