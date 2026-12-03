namespace KotaStrap.Enums
{
    public enum ShiftLockCursor
    {
        [EnumName(StaticName = "Roblox default")]
        Default,
        [EnumName(StaticName = "Kota Dot")]
        KotaDot,
        [EnumName(StaticName = "Kota Cross")]
        KotaCross,
        [EnumName(StaticName = "Kota Circle")]
        KotaCircle
    }

    public enum SkyboxType
    {
        [EnumName(StaticName = "Roblox default")]
        Default,
        [EnumName(StaticName = "Kota Night")]
        KotaNight,
        [EnumName(StaticName = "Kota Gray")]
        KotaGray,
        [EnumName(StaticName = "Kota Sunset")]
        KotaSunset,
        [EnumName(StaticName = "Kota Purple")]
        KotaPurple
    }

    public enum WatermarkCorner
    {
        [EnumName(StaticName = "Bottom right")]
        BottomRight,
        [EnumName(StaticName = "Bottom left")]
        BottomLeft,
        [EnumName(StaticName = "Top right")]
        TopRight,
        [EnumName(StaticName = "Top left")]
        TopLeft
    }

    public enum GraphicsApi
    {
        [EnumName(StaticName = "Automatic")]
        Automatic,
        [EnumName(StaticName = "Direct3D 11")]
        Direct3D11,
        [EnumName(StaticName = "Vulkan")]
        Vulkan,
        [EnumName(StaticName = "OpenGL")]
        OpenGL
    }
}
