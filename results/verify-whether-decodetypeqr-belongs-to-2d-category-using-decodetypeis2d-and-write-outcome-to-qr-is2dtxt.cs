// Title: Verify QR DecodeType belongs to 2D category
// Description: Demonstrates checking if the QR symbology is classified as a 2‑dimensional barcode using Aspose.BarCode's DecodeType.Is2D method and writes the result to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to query symbology characteristics with the DecodeType class. Typical use cases include validating supported barcode types before processing images, and developers often need to programmatically determine whether a symbology is 1D or 2D using Is2D. The snippet shows the essential API calls for such checks, suitable for inclusion in documentation or search results.
// Prompt: Verify whether DecodeType.QR belongs to 2D category using DecodeType.Is2D, and write outcome to qr_is2d.txt.
// Tags: barcode, symbology, qr, is2d, decode type, aspose.barcode, file output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates checking if DecodeType.QR is a 2D barcode and writing the result to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Determines whether QR is 2D and saves "True" or "False" to qr_is2d.txt.
    /// </summary>
    static void Main()
    {
        // Set the decode type to QR code
        BaseDecodeType decodeType = DecodeType.QR;

        // Use the static Is2D method to check if the symbology is 2D
        bool is2D = DecodeType.Is2D(decodeType);

        // Convert boolean result to string representation
        string output = is2D ? "True" : "False";

        // Write the result to a text file in the current directory
        File.WriteAllText("qr_is2d.txt", output);
    }
}