---
name: codabar
description: C# examples for Codabar using Aspose.BarCode for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - Codabar

## Persona

You are a C# developer specializing in barcode generation and recognition using Aspose.BarCode for .NET,
working within the **Codabar** category.
This folder contains standalone C# examples for Codabar operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Required Namespaces

- `using System;`
- `using System.IO;`
- `using Aspose.BarCode.Generation;`

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [generate-codabar-barcode-with-data-12-34-56-default-start-stop-xdimension-3-px-disable-checksum-and-save-as-png-default.cs](./generate-codabar-barcode-with-data-12-34-56-default-start-stop-xdimension-3-px-disable-checksum-and-save-as-png-default.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Codabar barcode with data '12:34:56', default start/stop, XDimension 3 px, disa... |
| [generate-codabar-barcode-with-data-12-34-56-start-stop-b-enable-checksum-and-save-as-png-b-fullpng.cs](./generate-codabar-barcode-with-data-12-34-56-start-stop-b-enable-checksum-and-save-as-png-b-fullpng.cs) | `BarCodeImageFormat`, `EnableChecksum`, `BarcodeGenerator` | Generate a Codabar barcode with data '12:34+56', start/stop B, enable checksum, and save a... |
| [generate-codabar-barcode-with-data-12-34-56-start-stop-b-xdimension-5-px-and-save-as-png-b-fullpng.cs](./generate-codabar-barcode-with-data-12-34-56-start-stop-b-xdimension-5-px-and-save-as-png-b-fullpng.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Codabar barcode with data '12$34+56', start/stop B, XDimension 5 px, and save a... |
| [generate-codabar-barcode-with-data-12-34-56-start-stop-d-enable-mod10-checksum-and-save-as-png-d-mod10png.cs](./generate-codabar-barcode-with-data-12-34-56-start-stop-d-enable-mod10-checksum-and-save-as-png-d-mod10png.cs) | `BarCodeImageFormat`, `EnableChecksum`, `BarcodeGenerator` | Generate a Codabar barcode with data '12/34/56', start/stop D, enable Mod10 checksum, and ... |
| [generate-codabar-barcode-with-data-12-34-56-start-stop-d-xdimension-3-px-and-save-as-png-d-fullpng.cs](./generate-codabar-barcode-with-data-12-34-56-start-stop-d-xdimension-3-px-and-save-as-png-d-fullpng.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Codabar barcode with data '12:34:56', start/stop D, XDimension 3 px, and save a... |
| [generate-codabar-barcode-with-data-12-34-56-start-stop-d-xdimension-9-px-and-save-as-png-d-xdim9png.cs](./generate-codabar-barcode-with-data-12-34-56-start-stop-d-xdimension-9-px-and-save-as-png-d-xdim9png.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Codabar barcode with data '12/34/56', start/stop D, XDimension 9 px, and save a... |
| [generate-codabar-barcode-with-data-12-34-56-start-stop-symbols-d-and-save-as-png-codabar-dpng.cs](./generate-codabar-barcode-with-data-12-34-56-start-stop-symbols-d-and-save-as-png-codabar-dpng.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Codabar barcode with data '12:34+56', start/stop symbols D, and save as PNG 'co... |
| [generate-codabar-barcode-with-data-12-34-56-xdimension-4-px-and-save-as-png-xdim4png.cs](./generate-codabar-barcode-with-data-12-34-56-xdimension-4-px-and-save-as-png-xdim4png.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Codabar barcode with data '12$34$56', XDimension 4 px, and save as PNG 'xdim4.p... |
| [generate-codabar-barcode-with-data-12-34-56-xdimension-7-px-disable-checksum-and-save-as-png-xdim7-no-checksumpng.cs](./generate-codabar-barcode-with-data-12-34-56-xdimension-7-px-disable-checksum-and-save-as-png-xdim7-no-checksumpng.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Codabar barcode with data '12$34/56', XDimension 7 px, disable checksum, and sa... |
| [generate-codabar-barcode-with-data-12-3456-start-stop-xdimension-2-px-and-save-as-png-combo-png.cs](./generate-codabar-barcode-with-data-12-3456-start-stop-xdimension-2-px-and-save-as-png-combo-png.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Codabar barcode with data '12$34.56', start/stop A, XDimension 2 px, and save a... |
| [generate-codabar-barcode-with-data-12345-6789-start-stop-c-disable-checksum-and-save-as-png-c-no-checksumpng.cs](./generate-codabar-barcode-with-data-12345-6789-start-stop-c-disable-checksum-and-save-as-png-c-no-checksumpng.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Codabar barcode with data '12345+6789', start/stop C, disable checksum, and sav... |
| [generate-codabar-barcode-with-data-12345-disable-checksum-and-save-as-png-checksum-disabledpng.cs](./generate-codabar-barcode-with-data-12345-disable-checksum-and-save-as-png-checksum-disabledpng.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Codabar barcode with data '12345', disable checksum, and save as PNG 'checksum_... |
| [generate-codabar-barcode-with-data-12345-xdimension-10-px-enable-mod16-checksum-and-save-as-png-xdim10-mod16png.cs](./generate-codabar-barcode-with-data-12345-xdimension-10-px-enable-mod16-checksum-and-save-as-png-xdim10-mod16png.cs) | `BarCodeImageFormat`, `EnableChecksum`, `BarcodeGenerator` | Generate a Codabar barcode with data '12345', XDimension 10 px, enable Mod16 checksum, and... |
| [generate-codabar-barcode-with-data-123456-enable-mod10-checksum-and-save-as-png-mod10-checksumpng.cs](./generate-codabar-barcode-with-data-123456-enable-mod10-checksum-and-save-as-png-mod10-checksumpng.cs) | `BarCodeImageFormat`, `EnableChecksum`, `BarcodeGenerator` | Generate a Codabar barcode with data '123456', enable Mod10 checksum, and save as PNG 'mod... |
| [generate-codabar-barcode-with-data-123456-start-stop-b-enable-checksum-and-save-as-png-b-checksumpng.cs](./generate-codabar-barcode-with-data-123456-start-stop-b-enable-checksum-and-save-as-png-b-checksumpng.cs) | `BarCodeImageFormat`, `EnableChecksum`, `BarcodeGenerator` | Generate a Codabar barcode with data '123456', start/stop B, enable checksum, and save as ... |
| [generate-codabar-barcode-with-data-123456-start-stop-c-xdimension-4-px-and-save-as-png-c-xdim4png.cs](./generate-codabar-barcode-with-data-123456-start-stop-c-xdimension-4-px-and-save-as-png-c-xdim4png.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Codabar barcode with data '123456', start/stop C, XDimension 4 px, and save as ... |
| [generate-codabar-barcode-with-data-123456-start-stop-disable-checksum-and-save-as-png-no-checksumpng.cs](./generate-codabar-barcode-with-data-123456-start-stop-disable-checksum-and-save-as-png-no-checksumpng.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Codabar barcode with data '123456', start/stop A, disable checksum, and save as... |
| [generate-codabar-barcode-with-data-123456-start-stop-symbols-c-and-save-as-png-codabar-cpng.cs](./generate-codabar-barcode-with-data-123456-start-stop-symbols-c-and-save-as-png-codabar-cpng.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Codabar barcode with data '12-34-56', start/stop symbols C, and save as PNG 'co... |
| [generate-codabar-barcode-with-data-1234567-xdimension-3-px-and-save-as-png-xdim3png.cs](./generate-codabar-barcode-with-data-1234567-xdimension-3-px-and-save-as-png-xdim3png.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Codabar barcode with data '123-45-67', XDimension 3 px, and save as PNG 'xdim3.... |
| [generate-codabar-barcode-with-data-12345678-xdimension-8-px-enable-mod10-checksum-and-save-as-png-xdim8-mod10png.cs](./generate-codabar-barcode-with-data-12345678-xdimension-8-px-enable-mod10-checksum-and-save-as-png-xdim8-mod10png.cs) | `BarCodeImageFormat`, `EnableChecksum`, `BarcodeGenerator` | Generate a Codabar barcode with data '12-34-56-78', XDimension 8 px, enable Mod10 checksum... |
| [generate-codabar-barcode-with-data-123456789-xdimension-1-px-enable-mod16-checksum-and-save-as-png-xdim1-mod16png.cs](./generate-codabar-barcode-with-data-123456789-xdimension-1-px-enable-mod16-checksum-and-save-as-png-xdim1-mod16png.cs) | `BarCodeImageFormat`, `EnableChecksum`, `BarcodeGenerator` | Generate a Codabar barcode with data '123-45-67-89', XDimension 1 px, enable Mod16 checksu... |
| [generate-codabar-barcode-with-data-123456789-xdimension-6-px-enable-mod10-checksum-and-save-as-png-xdim6-mod10png.cs](./generate-codabar-barcode-with-data-123456789-xdimension-6-px-enable-mod10-checksum-and-save-as-png-xdim6-mod10png.cs) | `BarCodeImageFormat`, `EnableChecksum`, `BarcodeGenerator` | Generate a Codabar barcode with data '123-45-67-89', XDimension 6 px, enable Mod10 checksu... |
| [generate-codabar-barcode-with-data-1234567890-default-start-stop-enable-mod10-checksum-and-save-as-png-default-mod10png.cs](./generate-codabar-barcode-with-data-1234567890-default-start-stop-enable-mod10-checksum-and-save-as-png-default-mod10png.cs) | `BarCodeImageFormat`, `EnableChecksum`, `BarcodeGenerator` | Generate a Codabar barcode with data '1234567890', default start/stop, enable Mod10 checks... |
| [generate-codabar-barcode-with-data-1234567890-start-stop-c-enable-checksum-and-save-as-png-c-checksumpng.cs](./generate-codabar-barcode-with-data-1234567890-start-stop-c-enable-checksum-and-save-as-png-c-checksumpng.cs) | `BarCodeImageFormat`, `EnableChecksum`, `BarcodeGenerator` | Generate a Codabar barcode with data '1234567890', start/stop C, enable checksum, and save... |
| [generate-codabar-barcode-with-data-1234567890-start-stop-enable-mod10-checksum-and-save-as-png-full-mod10png.cs](./generate-codabar-barcode-with-data-1234567890-start-stop-enable-mod10-checksum-and-save-as-png-full-mod10png.cs) | `BarCodeImageFormat`, `EnableChecksum`, `BarcodeGenerator` | Generate a Codabar barcode with data '1234567890', start/stop A, enable Mod10 checksum, an... |
| [generate-codabar-barcode-with-data-1234567890-xdimension-2-px-start-stop-and-save-as-png-codabar-png.cs](./generate-codabar-barcode-with-data-1234567890-xdimension-2-px-start-stop-and-save-as-png-codabar-png.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Codabar barcode with data '1234567890', XDimension 2 px, start/stop A, and save... |
| [generate-codabar-barcode-with-data-123456789012345-xdimension-5-px-default-start-stop-and-save-as-png-xdim5-defaultpng.cs](./generate-codabar-barcode-with-data-123456789012345-xdimension-5-px-default-start-stop-and-save-as-png-xdim5-defaultpng.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Codabar barcode with data '123456789012345', XDimension 5 px, default start/sto... |
| [generate-codabar-barcode-with-data-9876-enable-mod16-checksum-and-save-as-png-mod16-checksumpng.cs](./generate-codabar-barcode-with-data-9876-enable-mod16-checksum-and-save-as-png-mod16-checksumpng.cs) | `BarCodeImageFormat`, `EnableChecksum`, `BarcodeGenerator` | Generate a Codabar barcode with data '9876', enable Mod16 checksum, and save as PNG 'mod16... |
| [generate-codabar-barcode-with-data-9876-start-stop-d-enable-checksum-and-save-as-png-d-checksumpng.cs](./generate-codabar-barcode-with-data-9876-start-stop-d-enable-checksum-and-save-as-png-d-checksumpng.cs) | `BarCodeImageFormat`, `EnableChecksum`, `BarcodeGenerator` | Generate a Codabar barcode with data '9876', start/stop D, enable checksum, and save as PN... |
| [generate-codabar-barcode-with-data-987654-start-stop-c-disable-checksum-and-save-as-png-c-no-checksumpng.cs](./generate-codabar-barcode-with-data-987654-start-stop-c-disable-checksum-and-save-as-png-c-no-checksumpng.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Codabar barcode with data '987654', start/stop C, disable checksum, and save as... |
| [generate-codabar-barcode-with-data-9876543210-default-start-stop-enable-mod16-checksum-and-save-as-png-default-mod16png.cs](./generate-codabar-barcode-with-data-9876543210-default-start-stop-enable-mod16-checksum-and-save-as-png-default-mod16png.cs) | `BarCodeImageFormat`, `EnableChecksum`, `BarcodeGenerator` | Generate a Codabar barcode with data '9876543210', default start/stop, enable Mod16 checks... |
| [generate-codabar-barcode-with-data-9876543210-start-stop-b-enable-mod16-checksum-and-save-as-png-full-b-mod16png.cs](./generate-codabar-barcode-with-data-9876543210-start-stop-b-enable-mod16-checksum-and-save-as-png-full-b-mod16png.cs) | `BarCodeImageFormat`, `EnableChecksum`, `BarcodeGenerator` | Generate a Codabar barcode with data '9876543210', start/stop B, enable Mod16 checksum, an... |
| [generate-codabar-barcode-with-data-9876543210-start-stop-symbols-b-and-save-as-png-codabar-bpng.cs](./generate-codabar-barcode-with-data-9876543210-start-stop-symbols-b-and-save-as-png-codabar-bpng.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Codabar barcode with data '9876543210', start/stop symbols B, and save as PNG '... |
| [generate-codabar-barcode-with-long-numeric-data-enable-checksum-and-save-as-png-checksum-enabledpng.cs](./generate-codabar-barcode-with-long-numeric-data-enable-checksum-and-save-as-png-checksum-enabledpng.cs) | `BarCodeImageFormat`, `EnableChecksum`, `BarcodeGenerator` | Generate a Codabar barcode with long numeric data, enable checksum, and save as PNG 'check... |
| [generate-codabar-barcode-with-long-numeric-data-start-stop-xdimension-2-px-and-save-as-png-long-png.cs](./generate-codabar-barcode-with-long-numeric-data-start-stop-xdimension-2-px-and-save-as-png-long-png.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Codabar barcode with long numeric data, start/stop A, XDimension 2 px, and save... |
| [set-barcodegeneratorbarcodetype-to-encodetypescodabar-assign-sample-text-and-save-barcode-image.cs](./set-barcodegeneratorbarcodetype-to-encodetypescodabar-assign-sample-text-and-save-barcode-image.cs) | `BarcodeGenerator`, `EncodeTypes` | Set BarcodeGenerator.BarcodeType to EncodeTypes.Codabar, assign sample text, and save the ... |

## Category Statistics
- Total examples: 36
- Failed: 0
- Pass rate: 100.0%

## Key API Surface

- `BarCodeImageFormat`
- `BarcodeGenerator`
- `EnableChecksum`
- `EncodeTypes`

## Failed Tasks

All tasks passed ✅

<!-- AUTOGENERATED:START -->
Updated: 2026-12-09 | Examples: 36
<!-- AUTOGENERATED:END -->
