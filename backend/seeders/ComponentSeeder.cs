namespace PcShop.Seeders;

using Data;
using Models.Base;
using Models.Components;
using Models.FormFactor;

public static class ComponentSeeder
{
    // form factors
    public static readonly Guid AtxId = Guid.Parse("50000000-0000-0000-0000-000000000001");
    public static readonly Guid MicroAtxId = Guid.Parse("50000000-0000-0000-0000-000000000002");
    public static readonly Guid MiniItxId = Guid.Parse("50000000-0000-0000-0000-000000000003");
    public static readonly Guid M2Id = Guid.Parse("51000000-0000-0000-0000-000000000001");
    public static readonly Guid SataId = Guid.Parse("51000000-0000-0000-0000-000000000002");

    // Adds every component below that is not in the database yet (matched on Id),
    // so new entries also show up in a database that was seeded before.
    public static async Task SeedAsync(AppDbContext context)
    {
        SeedFormFactors(context);

        var existingIds = context.PcComponents.Select(c => c.Id).ToHashSet();
        var missing = AllComponents().Where(c => !existingIds.Contains(c.Id)).ToList();

        context.PcComponents.AddRange(missing);
        await context.SaveChangesAsync();
    }

    private static IEnumerable<PcComponent> AllComponents()
    {
        // ---------- CPU (60) ----------
        yield return Part(new CPU { Cores = 20, PerformanceCores = 8, Threads = 28, Socket = "LGA1700", Frequency = 3400, Cache = 33, Wattage = 125, HasIntegratedGraphics = true },
            Id("60", 1), "Intel", "Core i7-14700K", 399.00m, 25, 2023, "20-core desktop processor for gaming and creating.");
        yield return Part(new CPU { Cores = 14, PerformanceCores = 6, Threads = 20, Socket = "LGA1700", Frequency = 3500, Cache = 24, Wattage = 125, HasIntegratedGraphics = true },
            Id("60", 2), "Intel", "Core i5-14600K", 289.00m, 40, 2023, "14-core all-rounder for mid-range builds.");
        yield return Part(new CPU { Cores = 8, Threads = 16, Socket = "AM5", Frequency = 4200, Cache = 96, Wattage = 120, HasIntegratedGraphics = true },
            Id("60", 3), "AMD", "Ryzen 7 7800X3D", 449.00m, 15, 2023, "8-core gaming CPU with 3D V-Cache.");
        yield return Part(new CPU { Cores = 24, PerformanceCores = 8, Threads = 32, Socket = "LGA1700", Frequency = 3200, Cache = 36, Wattage = 125, HasIntegratedGraphics = true },
            Id("60", 4), "Intel", "Core i9-14900K", 589.00m, 8, 2023, "Flagship 24-core processor for heavy workloads.");
        yield return Part(new CPU { Cores = 10, PerformanceCores = 6, Threads = 16, Socket = "LGA1700", Frequency = 2500, Cache = 20, Wattage = 65, HasIntegratedGraphics = false },
            Id("60", 5), "Intel", "Core i5-14400F", 199.00m, 45, 2024, "Budget-friendly 10-core CPU without integrated graphics.");
        yield return Part(new CPU { Cores = 6, Threads = 12, Socket = "AM5", Frequency = 4700, Cache = 32, Wattage = 105, HasIntegratedGraphics = true },
            Id("60", 6), "AMD", "Ryzen 5 7600X", 229.00m, 35, 2022, "6-core AM5 entry point for gaming builds.");
        yield return Part(new CPU { Cores = 16, Threads = 32, Socket = "AM5", Frequency = 4500, Cache = 64, Wattage = 170, HasIntegratedGraphics = true },
            Id("60", 7), "AMD", "Ryzen 9 7950X", 549.00m, 10, 2022, "16-core powerhouse for rendering and compiling.");
        yield return Part(new CPU { Cores = 8, Threads = 16, Socket = "AM5", Frequency = 3800, Cache = 32, Wattage = 65, HasIntegratedGraphics = true },
            Id("60", 8), "AMD", "Ryzen 7 9700X", 359.00m, 20, 2024, "Efficient 8-core Zen 5 processor.");
        yield return Part(new CPU { Cores = 6, Threads = 12, Socket = "AM4", Frequency = 3500, Cache = 32, Wattage = 65, HasIntegratedGraphics = false },
            Id("60", 9), "AMD", "Ryzen 5 5600", 119.00m, 50, 2022, "Affordable AM4 CPU for budget builds.");
        yield return Part(new CPU { Cores = 8, Threads = 16, Socket = "AM5", Frequency = 4700, Cache = 96, Wattage = 120, HasIntegratedGraphics = true },
            Id("60", 10), "AMD", "Ryzen 7 9800X3D", 529.00m, 6, 2024, "Fastest gaming CPU with second-gen 3D V-Cache.");

        // ---------- GPU (61) ----------
        yield return Part(new GPU { VulkanVersion = 1.3, OpenglVersion = 4.6, CudaCores = 7168, Cores = 7168, VramAmount = 12, VramType = "GDDR6X", Frequency = 2475, Wattage = 220, Cooling = "Air", FansAmount = 2, Overclockable = true, Color = "Black", LengthMm = 267 },
            Id("61", 1), "NVIDIA", "GeForce RTX 4070 Super", 619.00m, 12, 2024, "1440p gaming card with DLSS 3.");
        yield return Part(new GPU { VulkanVersion = 1.3, OpenglVersion = 4.6, CudaCores = 16384, Cores = 16384, VramAmount = 24, VramType = "GDDR6X", Frequency = 2520, Wattage = 450, Cooling = "Air", FansAmount = 3, Overclockable = true, Color = "Black", LengthMm = 336 },
            Id("61", 2), "NVIDIA", "GeForce RTX 4090", 1899.00m, 4, 2022, "Top-end card for 4K gaming and rendering.");
        yield return Part(new GPU { VulkanVersion = 1.3, OpenglVersion = 4.6, Cores = 3840, VramAmount = 16, VramType = "GDDR6", Frequency = 2430, Wattage = 263, Cooling = "Air", FansAmount = 3, Overclockable = true, Color = "Black", LengthMm = 322 },
            Id("61", 3), "AMD", "Radeon RX 7800 XT", 529.00m, 18, 2023, "16 GB card with strong value at 1440p.");
        yield return Part(new GPU { VulkanVersion = 1.3, OpenglVersion = 4.6, CudaCores = 3072, Cores = 3072, VramAmount = 8, VramType = "GDDR6", Frequency = 2460, Wattage = 115, Cooling = "Air", FansAmount = 2, Overclockable = true, Color = "Black", LengthMm = 240 },
            Id("61", 4), "NVIDIA", "GeForce RTX 4060", 299.00m, 30, 2023, "Efficient 1080p gaming card.");
        yield return Part(new GPU { VulkanVersion = 1.3, OpenglVersion = 4.6, CudaCores = 4352, Cores = 4352, VramAmount = 16, VramType = "GDDR6", Frequency = 2535, Wattage = 165, Cooling = "Air", FansAmount = 2, Overclockable = true, Color = "Black", LengthMm = 251 },
            Id("61", 5), "NVIDIA", "GeForce RTX 4060 Ti 16GB", 449.00m, 14, 2023, "Mid-range card with extra VRAM for creators.");
        yield return Part(new GPU { VulkanVersion = 1.3, OpenglVersion = 4.6, CudaCores = 10240, Cores = 10240, VramAmount = 16, VramType = "GDDR6X", Frequency = 2550, Wattage = 320, Cooling = "Air", FansAmount = 3, Overclockable = true, Color = "Black", LengthMm = 310 },
            Id("61", 6), "NVIDIA", "GeForce RTX 4080 Super", 1049.00m, 7, 2024, "High-end card for 4K gaming.");
        yield return Part(new GPU { VulkanVersion = 1.3, OpenglVersion = 4.6, Cores = 2048, VramAmount = 8, VramType = "GDDR6", Frequency = 2655, Wattage = 165, Cooling = "Air", FansAmount = 2, Overclockable = true, Color = "Black", LengthMm = 204 },
            Id("61", 7), "AMD", "Radeon RX 7600", 259.00m, 25, 2023, "Compact card for budget 1080p gaming.");
        yield return Part(new GPU { VulkanVersion = 1.3, OpenglVersion = 4.6, Cores = 6144, VramAmount = 24, VramType = "GDDR6", Frequency = 2500, Wattage = 355, Cooling = "Air", FansAmount = 3, Overclockable = true, Color = "Black", LengthMm = 287 },
            Id("61", 8), "AMD", "Radeon RX 7900 XTX", 949.00m, 9, 2022, "AMD's flagship with 24 GB of VRAM.");
        yield return Part(new GPU { VulkanVersion = 1.3, OpenglVersion = 4.6, Cores = 2560, VramAmount = 12, VramType = "GDDR6", Frequency = 2670, Wattage = 190, Cooling = "Air", FansAmount = 2, Overclockable = true, Color = "Black", LengthMm = 272 },
            Id("61", 9), "Intel", "Arc B580", 289.00m, 16, 2024, "Value 1440p card with 12 GB of VRAM.");
        yield return Part(new GPU { VulkanVersion = 1.4, OpenglVersion = 4.6, CudaCores = 6144, Cores = 6144, VramAmount = 12, VramType = "GDDR7", Frequency = 2510, Wattage = 250, Cooling = "Air", FansAmount = 2, Overclockable = true, Color = "Black", LengthMm = 242 },
            Id("61", 10), "NVIDIA", "GeForce RTX 5070", 619.00m, 11, 2025, "Blackwell card with DLSS 4 support.");

        // ---------- Motherboard (62) ----------
        yield return Part(new Motherboard { FormFactorId = AtxId, Socket = "LGA1700", PcieSlots = 3, RamSlots = 4, RamType = "DDR5", MaxRamCapacityGb = 192, SataConnections = 4, OnboardWifiVersion = "Wi-Fi 6E" },
            Id("62", 1), "ASUS", "ROG Strix Z790-E", 429.00m, 10, 2022, "Feature-rich Z790 board for Intel 12th-14th gen.");
        yield return Part(new Motherboard { FormFactorId = MicroAtxId, Socket = "AM5", PcieSlots = 2, RamSlots = 4, RamType = "DDR5", MaxRamCapacityGb = 192, SataConnections = 4, OnboardWifiVersion = "Wi-Fi 6E" },
            Id("62", 2), "MSI", "B650M Mortar WiFi", 199.00m, 20, 2023, "Compact AM5 board with DDR5 support.");
        yield return Part(new Motherboard { FormFactorId = MicroAtxId, Socket = "LGA1700", PcieSlots = 2, RamSlots = 4, RamType = "DDR4", MaxRamCapacityGb = 128, SataConnections = 4 },
            Id("62", 3), "Gigabyte", "B760M DS3H DDR4", 109.00m, 30, 2023, "Budget Intel board that reuses DDR4 memory.");
        yield return Part(new Motherboard { FormFactorId = MiniItxId, Socket = "AM5", PcieSlots = 1, RamSlots = 2, RamType = "DDR5", MaxRamCapacityGb = 96, SataConnections = 2, OnboardWifiVersion = "Wi-Fi 6E" },
            Id("62", 4), "ASUS", "ROG Strix B650E-I Gaming WiFi", 319.00m, 8, 2022, "Mini-ITX AM5 board for small builds.");
        yield return Part(new Motherboard { FormFactorId = AtxId, Socket = "AM5", PcieSlots = 3, RamSlots = 4, RamType = "DDR5", MaxRamCapacityGb = 192, SataConnections = 4, OnboardWifiVersion = "Wi-Fi 6E" },
            Id("62", 5), "MSI", "MAG X670E Tomahawk WiFi", 289.00m, 12, 2023, "Well-rounded X670E board with PCIe 5.0.");
        yield return Part(new Motherboard { FormFactorId = AtxId, Socket = "AM4", PcieSlots = 3, RamSlots = 4, RamType = "DDR4", MaxRamCapacityGb = 128, SataConnections = 6 },
            Id("62", 6), "ASRock", "B550 Steel Legend", 139.00m, 15, 2020, "Sturdy AM4 board for Ryzen 5000.");

        // ---------- RAM (63) ----------
        yield return Part(new RAM { Type = "DDR5", Frequency = 6000, Size = 32, Color = "Black", Wattage = 10 },
            Id("63", 1), "Corsair", "Vengeance 32GB (2x16) DDR5-6000", 109.00m, 50, 2022, "Dual-channel DDR5 kit.");
        yield return Part(new RAM { Type = "DDR5", Frequency = 6400, Size = 64, Color = "Silver", Wattage = 12 },
            Id("63", 2), "G.Skill", "Trident Z5 RGB 64GB (2x32) DDR5-6400", 219.00m, 20, 2023, "High-capacity RGB kit for workstations.");
        yield return Part(new RAM { Type = "DDR5", Frequency = 5200, Size = 16, Color = "Black", Wattage = 8 },
            Id("63", 3), "Kingston", "Fury Beast 16GB (2x8) DDR5-5200", 59.00m, 40, 2022, "Entry-level DDR5 kit.");
        yield return Part(new RAM { Type = "DDR4", Frequency = 3200, Size = 16, Color = "Black", Wattage = 6 },
            Id("63", 4), "Corsair", "Vengeance LPX 16GB (2x8) DDR4-3200", 39.00m, 60, 2015, "Low-profile DDR4 kit that fits under any cooler.");
        yield return Part(new RAM { Type = "DDR4", Frequency = 3600, Size = 32, Color = "Black", Wattage = 7 },
            Id("63", 5), "Kingston", "Fury Beast 32GB (2x16) DDR4-3600", 69.00m, 35, 2021, "Fast DDR4 kit for AM4 and older Intel boards.");
        yield return Part(new RAM { Type = "DDR5", Frequency = 6000, Size = 32, Color = "White", Wattage = 10 },
            Id("63", 6), "TeamGroup", "T-Force Delta RGB 32GB (2x16) DDR5-6000", 119.00m, 25, 2022, "White RGB kit for bright builds.");
        yield return Part(new RAM { Type = "DDR5", Frequency = 6600, Size = 96, Color = "Black", Wattage = 14 },
            Id("63", 7), "Corsair", "Dominator Titanium 96GB (2x48) DDR5-6600", 389.00m, 6, 2023, "Premium high-capacity kit.");
        yield return Part(new RAM { Type = "DDR5", Frequency = 6000, Size = 32, Color = "Black", Wattage = 10 },
            Id("63", 8), "G.Skill", "Flare X5 32GB (2x16) DDR5-6000 CL30", 114.00m, 30, 2022, "Low-latency kit tuned for AMD EXPO.");

        // ---------- Storage (64) ----------
        yield return Part(new Storage { FormFactorId = M2Id, StorageSize = 2000, Speed = 7450, Type = 1, Heatsink = 0, Wattage = 8 },
            Id("64", 1), "Samsung", "990 Pro 2TB", 179.00m, 30, 2022, "PCIe 4.0 NVMe SSD.");
        yield return Part(new Storage { FormFactorId = SataId, StorageSize = 1000, Speed = 560, Type = 0, Wattage = 5 },
            Id("64", 2), "Crucial", "MX500 1TB", 69.00m, 35, 2018, "2.5\" SATA SSD for extra storage.");
        yield return Part(new Storage { FormFactorId = M2Id, StorageSize = 1000, Speed = 7300, Type = 1, Heatsink = 0, Wattage = 7 },
            Id("64", 3), "WD", "Black SN850X 1TB", 89.00m, 40, 2022, "Fast NVMe drive for games.");
        yield return Part(new Storage { FormFactorId = M2Id, StorageSize = 2000, Speed = 5000, Type = 1, Heatsink = 0, Wattage = 6 },
            Id("64", 4), "Crucial", "P3 Plus 2TB", 119.00m, 25, 2022, "Affordable PCIe 4.0 NVMe drive.");
        yield return Part(new Storage { FormFactorId = SataId, StorageSize = 500, Speed = 560, Type = 0, Wattage = 4 },
            Id("64", 5), "Samsung", "870 EVO 500GB", 54.00m, 30, 2021, "Reliable SATA SSD.");
        yield return Part(new Storage { FormFactorId = M2Id, StorageSize = 4000, Speed = 7300, Type = 1, Heatsink = 1, Wattage = 9 },
            Id("64", 6), "Seagate", "FireCuda 530 4TB (heatsink)", 349.00m, 8, 2021, "Large NVMe drive with a built-in heatsink.");
        yield return Part(new Storage { FormFactorId = M2Id, StorageSize = 1000, Speed = 3500, Type = 1, Heatsink = 0, Wattage = 5 },
            Id("64", 7), "Kingston", "NV2 1TB", 59.00m, 45, 2022, "Budget NVMe drive.");

        // ---------- Case (65) ----------
        yield return Part(new Case { FormFactorId = AtxId, Color = "White", PanelType = "Tempered glass", CableManagement = "Rear chamber", MaxGpuClearanceMm = 426, MaxCpuCoolerHeightMm = 167 },
            Id("65", 1), "Lian Li", "O11 Dynamic EVO", 169.00m, 15, 2022, "Dual-chamber showcase case.");
        yield return Part(new Case { FormFactorId = MicroAtxId, Color = "Black", PanelType = "Tempered glass", MaxGpuClearanceMm = 405, MaxCpuCoolerHeightMm = 170 },
            Id("65", 2), "Fractal Design", "Pop Mini Air", 89.00m, 20, 2022, "Compact case with a mesh front.");
        yield return Part(new Case { FormFactorId = AtxId, Color = "Black", PanelType = "Tempered glass", CableManagement = "Cable bar", MaxGpuClearanceMm = 365, MaxCpuCoolerHeightMm = 165 },
            Id("65", 3), "NZXT", "H5 Flow", 94.00m, 25, 2022, "Airflow-focused mid tower.");
        yield return Part(new Case { FormFactorId = MiniItxId, Color = "Black", PanelType = "Tempered glass", MaxGpuClearanceMm = 330, MaxCpuCoolerHeightMm = 155 },
            Id("65", 4), "Cooler Master", "MasterBox NR200P", 99.00m, 12, 2020, "Small form factor case that fits full-size GPUs.");
        yield return Part(new Case { FormFactorId = AtxId, Color = "White", PanelType = "Tempered glass", CableManagement = "RapidRoute", MaxGpuClearanceMm = 360, MaxCpuCoolerHeightMm = 170 },
            Id("65", 5), "Corsair", "4000D Airflow", 104.00m, 18, 2020, "Popular mid tower with easy cable routing.");

        // ---------- Cooling (66) ----------
        yield return Part(new Cooling { Type = "Air", HeightMm = 165 },
            Id("66", 1), "Noctua", "NH-D15", 109.00m, 25, 2014, "Dual-tower air cooler.");
        yield return Part(new Cooling { Type = "Liquid" },
            Id("66", 2), "Arctic", "Liquid Freezer III 360", 99.00m, 20, 2024, "360 mm all-in-one liquid cooler.");
        yield return Part(new Cooling { Type = "Air", HeightMm = 155 },
            Id("66", 3), "be quiet!", "Pure Rock 2", 39.00m, 40, 2020, "Quiet single-tower cooler.");
        yield return Part(new Cooling { Type = "Air", HeightMm = 155 },
            Id("66", 4), "Thermalright", "Peerless Assassin 120 SE", 39.00m, 35, 2022, "Dual-tower performance on a budget.");
        yield return Part(new Cooling { Type = "Liquid" },
            Id("66", 5), "NZXT", "Kraken 240", 129.00m, 15, 2023, "240 mm AIO with an LCD pump cap.");

        // ---------- PSU (67) ----------
        yield return Part(new PSU { Wattage = 850, Rating = "80+ Gold", Modular = 2 },
            Id("67", 1), "Corsair", "RM850x", 139.00m, 30, 2021, "850 W fully modular power supply.");
        yield return Part(new PSU { Wattage = 650, Rating = "80+ Gold", Modular = 2 },
            Id("67", 2), "be quiet!", "Pure Power 12 M 650W", 89.00m, 25, 2023, "650 W power supply for mid-range builds.");
        yield return Part(new PSU { Wattage = 1000, Rating = "80+ Gold", Modular = 2 },
            Id("67", 3), "Seasonic", "Focus GX-1000", 179.00m, 10, 2021, "1000 W unit for high-end GPUs.");
        yield return Part(new PSU { Wattage = 650, Rating = "80+ Bronze", Modular = 0 },
            Id("67", 4), "Corsair", "CX650", 69.00m, 35, 2023, "Budget non-modular power supply.");
        yield return Part(new PSU { Wattage = 750, Rating = "80+ Gold", Modular = 2 },
            Id("67", 5), "MSI", "MAG A750GL PCIE5", 99.00m, 20, 2023, "750 W unit with a native 12VHPWR cable.");

        // ---------- Network card (68) ----------
        yield return Part(new NetworkCard { WifiType = "Wi-Fi 6E", BluetoothType = "5.3", MaxSpeed = 5400, PcieLevel = 1 },
            Id("68", 1), "TP-Link", "Archer TXE75E", 59.00m, 15, 2022, "Wi-Fi 6E and Bluetooth 5.3 PCIe card.");
        yield return Part(new NetworkCard { WifiType = "Wi-Fi 6", BluetoothType = "5.0", MaxSpeed = 3000, PcieLevel = 1 },
            Id("68", 2), "ASUS", "PCE-AX3000", 39.00m, 20, 2020, "Wi-Fi 6 card with Bluetooth 5.0.");
        yield return Part(new NetworkCard { WifiType = "Wi-Fi 6E", BluetoothType = "5.2", MaxSpeed = 2400, PcieLevel = 1 },
            Id("68", 3), "Gigabyte", "GC-WBAX210", 45.00m, 18, 2021, "Intel AX210 based Wi-Fi 6E card.");

        // ---------- Sticker (69) ----------
        yield return Part(new Sticker { WidthMm = 50, HeightMm = 50 },
            Id("69", 1), "PC Shop", "Logo sticker", 2.50m, 500, 2026, "Small logo sticker for the case.");
        yield return Part(new Sticker { WidthMm = 300, HeightMm = 150 },
            Id("69", 2), "PC Shop", "Side panel decal", 9.95m, 100, 2026, "Large decal for the side panel.");
        yield return Part(new Sticker { WidthMm = 200, HeightMm = 80 },
            Id("69", 3), "PC Shop", "Flame decal", 6.95m, 150, 2026, "Flame decal for the front panel.");
        yield return Part(new Sticker { WidthMm = 40, HeightMm = 40 },
            Id("69", 4), "PC Shop", "Pixel heart", 1.95m, 300, 2026, "Tiny pixel-art heart sticker.");
    }

    // Fills the fields every component shares, so the list above stays readable.
    private static T Part<T>(T part, Guid id, string brand, string model, decimal price, int stock, int releaseYear, string description)
        where T : PcComponent
    {
        part.Id = id;
        part.Brand = brand;
        part.Model = model;
        part.CurrentPrice = price;
        part.StockQuantity = stock;
        part.ReleaseYear = releaseYear;
        part.Description = description;
        part.ImageUrl = "";
        return part;
    }

    // Id("60", 1) -> 60000000-0000-0000-0000-000000000001
    private static Guid Id(string prefix, int number)
        => Guid.Parse($"{prefix}000000-0000-0000-0000-{number:D12}");

    private static void SeedFormFactors(AppDbContext context)
    {
        if (!context.BoardFormFactors.Any())
        {
            context.BoardFormFactors.AddRange(
                new BoardFormFactor { Id = AtxId, Name = "ATX", SizeClass = 3 },
                new BoardFormFactor { Id = MicroAtxId, Name = "Micro-ATX", SizeClass = 2 },
                new BoardFormFactor { Id = MiniItxId, Name = "Mini-ITX", SizeClass = 1 });
        }

        if (!context.StorageFormFactors.Any())
        {
            context.StorageFormFactors.AddRange(
                new StorageFormFactor { Id = M2Id, Name = "M.2 2280" },
                new StorageFormFactor { Id = SataId, Name = "2.5\" SATA" });
        }
    }
}
