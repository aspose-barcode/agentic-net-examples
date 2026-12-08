// Title: Generate Han Xin Binary Barcode from 256‑Byte Array and Save as BMP
// Description: This example creates a Han Xin barcode in binary encoding using a 256‑byte data array and writes the result to a BMP image file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for Han Xin symbology in binary mode. It uses the BarcodeGenerator class with EncodeTypes.HanXin and configures HanXin.EncodeMode. Typical use cases include encoding binary data for high‑density storage or secure labeling, where developers need to produce BMP or other image formats from raw byte arrays.
// Prompt: Generate a Han Xin barcode in Binary mode using a 256‑byte array and save as BMP file.
// Tags: hanxin, binary, barcode, generation, bmp, aspose.barcode, encode-types, barcodegenerator

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Han Xin barcode in binary mode from a 256‑byte array
/// and saves it as a BMP image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Prepare a 256‑byte array filled with incremental sample data (0‑255)
        byte[] data = new byte[256];
        for (int i = 0; i < data.Length; i++)
        {
            data[i] = (byte)i;
        }

        // Create a BarcodeGenerator for Han Xin symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin))
        {
            // Assign the binary data as the code text
            generator.SetCodeText(data);

            // Set the encoding mode to Binary for Han Xin
            generator.Parameters.Barcode.HanXin.EncodeMode = HanXinEncodeMode.Binary;

            // Save the generated barcode as a BMP file
            generator.Save("hanxin_binary.bmp", BarCodeImageFormat.Bmp);
        }

        // Inform the user that the barcode image has been saved
        Console.WriteLine("Han Xin barcode saved as 'hanxin_binary.bmp'.");
    }
}