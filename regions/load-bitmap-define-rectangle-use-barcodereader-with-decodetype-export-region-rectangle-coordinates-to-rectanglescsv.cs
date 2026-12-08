// Title: Export barcode region coordinates from a bitmap to CSV
// Description: Loads an image, restricts scanning to a defined rectangle, reads QR and Code128 barcodes, and writes each barcode's region data to a CSV file.
// Category-Description: This example demonstrates Aspose.BarCode recognition using BarCodeReader with a region of interest. It shows how to configure DecodeType filters, process a bitmap, and extract detailed barcode region information (position, size, angle, type, and text). Developers working on image‑based barcode scanning, selective area processing, or data export scenarios commonly use these APIs to improve performance and integrate results into downstream systems.
// Prompt: Load bitmap, define Rectangle, use BarCodeReader with DecodeType, export region rectangle coordinates to rectangles.csv.
// Tags: barcode, qr, code128, region, csv, export, aspose.barcode, barcodereader, decode, rectangle

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates how to read barcodes from a specific region of an image
/// and export the detected barcode region details to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Loads a bitmap, defines a scanning rectangle,
    /// reads QR and Code128 barcodes, and writes region data to "rectangles.csv".
    /// </summary>
    static void Main()
    {
        // Path to the source image (adjust as needed)
        string imagePath = "sample.png";

        // Verify that the image file exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Define a region of interest within the image (X, Y, Width, Height)
        Rectangle region = new Rectangle(0, 0, 300, 200);

        // Create a bitmap from the image file and initialize BarCodeReader
        // with the region and the desired barcode symbologies (QR and Code128)
        using (Bitmap bitmap = new Bitmap(imagePath))
        using (BarCodeReader reader = new BarCodeReader(bitmap, region, DecodeType.QR, DecodeType.Code128))
        {
            // Perform barcode detection within the specified region
            BarCodeResult[] results = reader.ReadBarCodes();

            // Prepare CSV header and data lines
            List<string> csvLines = new List<string>();
            csvLines.Add("X,Y,Width,Height,Angle,CodeType,CodeText");

            // Iterate over each detected barcode and extract region details
            foreach (BarCodeResult result in results)
            {
                var rect = result.Region.Rectangle;
                string line = $"{rect.X},{rect.Y},{rect.Width},{rect.Height},{result.Region.Angle},{result.CodeTypeName},{result.CodeText}";
                csvLines.Add(line);
            }

            // Write all collected lines to the output CSV file
            File.WriteAllLines("rectangles.csv", csvLines);
            Console.WriteLine($"Exported {results.Length} barcode region(s) to rectangles.csv");
        }
    }
}