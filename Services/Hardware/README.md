# Services/Hardware Directory

POS, printing, scale, and serial peripheral services:

- `HardwareSettings.cs`: Persists printer selections, thermal paper width (80mm/58mm), cash drawer behavior, weighing-scale configuration, and pole display port in `%AppData%\GStockSW4\hardware.json`.
- `ScaleBarcodeParser.cs`: Parses 13-digit EAN-13 weighing-scale barcodes (prefixes `20`–`29`) into PLU codes, weight in kg, or encoded price.
- `RawPrinterService.cs`: Direct `winspool.drv` RAW spooling for ESC/POS thermal receipts and RJ11 cash drawer kick pulses (`ESC p 0 25 250`).
- `AclasScaleService.cs`: Inspects `Hardware\AclasSDK.dll` / `AclasSDK.ini` architecture and exports Aclas PLU import tables for M3/LS2X scales.
- `SerialHardwareService.cs`: Enumerates Windows COM ports and communicates with VFD customer pole displays and RS-232 scales.
