// Title: Generate a Code128 barcode with a custom font and save as PNG
// Description: Demonstrates creating a Code128 barcode containing twenty characters using a manually loaded TrueType font, then saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to load custom fonts via the .NET Standard/Core font backend and apply them using FontMode.Manual. It covers the BarcodeGenerator class, EncodeTypes, and font handling with PrivateFontCollection, useful for developers needing custom typography in barcodes.
// Prompt: Generate a Code128 barcode with twenty characters using the custom font and save as "code128_long.png". Use FontMode.Manual with the documented .NET Standard/Core font backend.
// Tags: code128, barcode generation, custom font, png, fontmode.manual, aspnet.barcode, aspose.barcode

using System;
using System.IO;
using System.Runtime.InteropServices;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Text;

namespace Code128LongBarcode
{
    /// <summary>
    /// Utility class for loading custom TrueType fonts into the Aspose.Drawing font collections.
    /// </summary>
    public static class AsposeFontsLoader
    {
        /// <summary>
        /// Registers a font from a file path by opening a stream and delegating to RegisterFontFromStream.
        /// </summary>
        /// <param name="fontName">The full path to the TrueType font file.</param>
        public static void RegisterFontFromFile(string fontName)
        {
            using (Stream fontStream = new FileStream(fontName, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                RegisterFontFromStream(fontStream);
            }
        }

        /// <summary>
        /// Registers a font from a stream by adding it to a private collection and then to the installed collection.
        /// </summary>
        /// <param name="fontStream">The stream containing the font data.</param>
        public static void RegisterFontFromStream(Stream fontStream)
        {
            PrivateFontCollection collection = new PrivateFontCollection();
            AddFontData(collection, fontStream);
            InstalledFontCollection installed = new InstalledFontCollection();
            installed.AddFamilies(collection.Families);
        }

        /// <summary>
        /// Reads the font data from the provided stream and adds it to the given private font collection.
        /// </summary>
        /// <param name="privateCollection">The private font collection to receive the font.</param>
        /// <param name="fontStream">The stream containing the font bytes.</param>
        public static void AddFontData(PrivateFontCollection privateCollection, Stream fontStream)
        {
            byte[] fontData = new byte[fontStream.Length];
            fontStream.Position = 0;
            fontStream.Read(fontData, 0, fontData.Length);
            IntPtr dataPointer = Marshal.AllocHGlobal(fontData.Length);
            try
            {
                Marshal.Copy(fontData, 0, dataPointer, fontData.Length);
                privateCollection.AddMemoryFont(dataPointer, fontData.Length);
            }
            finally
            {
                Marshal.FreeHGlobal(dataPointer);
            }
        }
    }

    /// <summary>
    /// Example program that generates a Code128 barcode using a custom font and saves it as a PNG image.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point. Loads the custom font if available, creates a Code128 barcode with twenty characters, applies the font, and saves the result.
        /// </summary>
        static void Main()
        {
            // Path to the custom TrueType font file.
            string fontPath = "customfont.ttf";

            // Attempt to load the custom font; fall back to the default if not found.
            if (File.Exists(fontPath))
            {
                AsposeFontsLoader.RegisterFontFromFile(fontPath);
                Console.WriteLine($"Custom font loaded from '{fontPath}'.");
            }
            else
            {
                Console.WriteLine($"Font file '{fontPath}' not found. Using default font.");
            }

            // The barcode text – exactly 20 characters.
            string codeText = "12345678901234567890";

            // Create a BarcodeGenerator for Code128 with the specified text.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Use manual font mode to apply the custom font.
                generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;
                generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "CustomFont";
                generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f;

                // Save the generated barcode as a PNG image.
                generator.Save("code128_long.png", BarCodeImageFormat.Png);
            }

            Console.WriteLine("Barcode saved as 'code128_long.png'.");
        }
    }
}