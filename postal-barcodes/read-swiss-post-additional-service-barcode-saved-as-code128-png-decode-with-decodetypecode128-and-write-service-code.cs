// Title: Decode Swiss Post Additional Service barcode from a Code128 PNG image
// Description: Demonstrates reading a Swiss Post Additional Service barcode stored as a PNG file using Aspose.BarCode, decoding it with DecodeType.Code128, and writing the extracted service code to the console.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to use the BarCodeReader class with a specific DecodeType to extract data from images. Typical use cases include processing postal service barcodes, inventory tags, and other machine‑readable symbols. Developers often need to load an image, verify its existence, decode the barcode, and handle cases where no barcode is found—common steps illustrated here for easy reference.
/// Prompt: Read a Swiss Post Additional Service barcode saved as Code128 PNG, decode with DecodeType.Code128, and write service code.
/// Tags: barcode, code128, decode, png, aspose.barcode, barcoderecognition, swisspost, additionalservice

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a Swiss Post Additional Service barcode from a PNG image,
/// decodes it using Code128, and outputs the service code.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Performs barcode detection and displays the result.
    /// </summary>
    static void Main()
    {
        // Build the full path to the PNG image containing the barcode.
        string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "SwissPostAdditionalServiceAsCode128.png");

        // Verify that the image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return;
        }

        // Initialize the barcode reader for the image, specifying Code128 as the expected symbology.
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            bool anyFound = false;

            // Iterate through all detected barcodes in the image.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Output the decoded service code to the console.
                Console.WriteLine($"Service code: {result.CodeText}");
                anyFound = true;
            }

            // Inform the user if no barcode was detected.
            if (!anyFound)
            {
                Console.WriteLine("No barcode detected in the image.");
            }
        }
    }
}