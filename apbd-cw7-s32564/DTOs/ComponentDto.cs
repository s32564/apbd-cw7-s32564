namespace apbd_cw7_s32564.DTOs;

public class ComponentDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ManufacturerDto? Manufacturer { get; set; }
    public ComponentTypeDto? Type { get; set; }
}