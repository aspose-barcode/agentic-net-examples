// Title: Generate Code128 barcode PNG using a custom TrueType font
// Description: Demonstrates loading a local TrueType font into Aspose.BarCode, configuring manual font mode, and saving a Code128 barcode as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode font handling category, illustrating how to register external fonts with PrivateFontCollection and InstalledFontCollection, set FontMode.Manual, and generate barcodes. It covers key API classes such as BarcodeGenerator, CodeTextParameters, FontMode, and font registration helpers, useful for developers needing custom typography in barcode images.
// Prompt: Generate a Code128 PNG with a local font loaded through the documented AddFontData helper and registered font collection. Use FontMode.Manual with the documented .NET Standard/Core font backend.
// Tags: code128, barcode, png, custom font, fontmode.manual, aspose.barcode, font registration

using System;
using System.IO;
using System.Runtime.InteropServices;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Text;

namespace BarcodeExample
{
    /// <summary>
    /// Helper class for loading TrueType fonts from file or stream and registering them with the system font collections.
    /// </summary>
    public class AsposeFontsLoader
    {
        /// <summary>
        /// Registers a font from a file path by opening a read‑only stream and delegating to <see cref="RegisterFontFromStream"/>.
        /// </summary>
        /// <param name="fontName">Full path to the TrueType font file.</param>
        public static void RegisterFontFromFile(string fontName)
        {
            // Open the font file as a read‑only stream.
            using (Stream fontStream = new FileStream(fontName, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                RegisterFontFromStream(fontStream);
            }
        }

        /// <summary>
        /// Registers a font from a provided stream by adding it to a private collection and then merging it into the installed collection.
        /// </summary>
        /// <param name="fontStream">Stream containing the font data.</param>
        public static void RegisterFontFromStream(Stream fontStream)
        {
            // Create a private collection to hold the font temporarily.
            PrivateFontCollection collection = new PrivateFontCollection();

            // Load the font data into the private collection.
            AddFontData(collection, fontStream);

            // Merge the private collection into the installed fonts so Aspose.BarCode can use it.
            InstalledFontCollection installed = new InstalledFontCollection();
            installed.AddFamilies(collection.Families);
        }

        /// <summary>
        /// Reads the raw font bytes from a stream and adds them to a <see cref="PrivateFontCollection"/> using unmanaged memory.
        /// </summary>
        /// <param name="privateCollection">The private font collection to populate.</param>
        /// <param name="fontStream">Stream containing the font bytes.</param>
        public static void AddFontData(PrivateFontCollection privateCollection, Stream fontStream)
        {
            // Allocate a byte array sized to the stream length.
            byte[] fontData = new byte[fontStream.Length];
            fontStream.Position = 0;
            fontStream.Read(fontData, 0, fontData.Length);

            // Allocate unmanaged memory and copy the font data there.
            IntPtr dataPointer = Marshal.AllocHGlobal(fontData.Length);
            try
            {
                Marshal.Copy(fontData, 0, dataPointer, fontData.Length);
                // Add the font from memory to the private collection.
                privateCollection.AddMemoryFont(dataPointer, fontData.Length);
            }
            finally
            {
                // Ensure the unmanaged memory is released.
                Marshal.FreeHGlobal(dataPointer);
            }
        }
    }

    class Program
    {
        /// <summary>
        /// Entry point: loads a custom font (if present), configures a Code128 barcode generator with manual font mode, and saves the result as a PNG file.
        /// </summary>
        static void Main()
        {
            // Path to the custom TrueType font file.
            string fontPath = "customfont.ttf";

            // Attempt to load the custom font; fall back to the default system font if not found.
            if (File.Exists(fontPath))
            {
                AsposeFontsLoader.RegisterFontFromFile(fontPath);
                Console.WriteLine($"Font loaded from '{fontPath}'.");
            }
            else
            {
                Console.WriteLine($"Font file '{fontPath}' not found. Using default font.");
            }

            // Output file for the generated barcode image.
            string outputPath = "code128.png";

            // Create a barcode generator for Code128 with the desired text.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Aspose.BarCode"))
            {
                // Set basic barcode dimensions.
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Parameters.Barcode.BarHeight.Pixels = 80;

                // Configure manual font mode and specify the custom font properties.
                generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;
                generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "CustomFont";
                generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f;
                generator.Parameters.Barcode.CodeTextParameters.Font.Style = FontStyle.Bold;

                // Save the barcode as a PNG image.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            Console.WriteLine($"Barcode saved to '{outputPath}'.");
        }
    }
}