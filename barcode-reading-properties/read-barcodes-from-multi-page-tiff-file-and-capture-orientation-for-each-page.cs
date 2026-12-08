// Title: Read barcodes from each page of a multi‑page TIFF and report orientation
// Description: Demonstrates how to load a multi‑page TIFF, extract each page as an image, and use Aspose.BarCode to detect barcodes while capturing their rotation angle.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating frame‑by‑frame processing of multi‑page image formats. It uses Aspose.Drawing for TIFF handling, Aspose.BarCode.BarCodeRecognition.BarCodeReader for decoding, and shows typical use cases such as inventory scanning of scanned documents where barcode orientation must be known. Developers often need to iterate over image frames, convert them to a supported format, and retrieve barcode metadata like type, text, and angle.
// Prompt: Read barcodes from a multi‑page TIFF file and capture orientation for each page.
// Tags: barcode, tiff, multi-page, orientation, barcodereader, aspose.barcode, aspose.drawing, decode

using System;
using System.IO;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading barcodes from each page of a multi‑page TIFF file and reporting their orientation.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Loads the TIFF, iterates through its pages, decodes barcodes, and prints results.
    /// </summary>
    static void Main()
    {
        // Path to the multi‑page TIFF file (adjust as needed)
        string tiffPath = "MultiPageBarcodes.tif";

        // Verify that the file exists before proceeding
        if (!File.Exists(tiffPath))
        {
            Console.WriteLine($"File not found: {tiffPath}");
            return;
        }

        // Load the TIFF image using Aspose.Drawing
        using (Bitmap tiffImage = new Bitmap(tiffPath))
        {
            // Determine how many pages (frames) the TIFF contains
            int pageCount = tiffImage.GetFrameCount(FrameDimension.Page);
            Console.WriteLine($"Total pages in TIFF: {pageCount}");

            // Process each page individually
            for (int pageIndex = 0; pageIndex < pageCount; pageIndex++)
            {
                // Activate the current page/frame
                tiffImage.SelectActiveFrame(FrameDimension.Page, pageIndex);

                // Convert the selected frame to PNG and store it in a memory stream
                using (MemoryStream ms = new MemoryStream())
                {
                    tiffImage.Save(ms, ImageFormat.Png);
                    ms.Position = 0; // Reset stream position for reading

                    // Initialize the barcode reader for the current page image
                    using (BarCodeReader reader = new BarCodeReader(ms, DecodeType.AllSupportedTypes))
                    {
                        bool anyFound = false;

                        // Iterate through all detected barcodes on the page
                        foreach (var result in reader.ReadBarCodes())
                        {
                            anyFound = true;
                            double angle = result.Region.Angle; // Capture orientation angle
                            Console.WriteLine($"Page {pageIndex + 1}: Type={result.CodeTypeName}, Text={result.CodeText}, Orientation={angle}°");
                        }

                        // Inform if no barcodes were detected on this page
                        if (!anyFound)
                        {
                            Console.WriteLine($"Page {pageIndex + 1}: No barcode detected.");
                        }
                    }
                }
            }
        }
    }
}