// Title: Decode Australia Post barcodes from a multi‑page TIFF
// Description: Demonstrates how to read and decode Australia Post barcodes embedded in each page of a multi‑page TIFF file using Aspose.BarCode.
// Category-Description: This example belongs to the barcode decoding category of Aspose.BarCode. It showcases the BarCodeReader class with DecodeType.AustraliaPost to process image files page‑by‑page. Typical use cases include extracting postal information from scanned mail pieces or batch‑processing TIFF documents. Developers often need to configure barcode settings such as CustomerInformationInterpretingType before iterating over detection results.
// Prompt: Decode an Australia Post barcode from a multi‑page TIFF and process each page sequentially.
// Tags: australia post, barcode decoding, tiff, multi-page, aspose.barcode, barcodereader, decode type

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads Australia Post barcodes from each page of a multi‑page TIFF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the TIFF, configures the reader, and outputs detected barcode information.
    /// </summary>
    static void Main()
    {
        // Path to the multi‑page TIFF file containing Australia Post barcodes
        string tiffPath = "MultiPageAustraliaPost.tiff";

        // Verify that the file exists before attempting to read it
        if (!File.Exists(tiffPath))
        {
            Console.WriteLine($"File not found: {tiffPath}");
            return;
        }

        // Initialize BarCodeReader for Australia Post symbology on the specified TIFF file
        using (var reader = new BarCodeReader(tiffPath, DecodeType.AustraliaPost))
        {
            // Set decoding options – interpret customer information using the C‑Table format
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.CTable;

            // Iterate through each detected barcode (Aspose.BarCode reads each page sequentially)
            foreach (var result in reader.ReadBarCodes())
            {
                Console.WriteLine("Barcode detected:");
                Console.WriteLine($"  Type: {result.CodeTypeName}");
                Console.WriteLine($"  Text: {result.CodeText}");
            }
        }
    }
}