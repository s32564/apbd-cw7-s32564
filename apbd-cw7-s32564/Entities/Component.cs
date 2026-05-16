namespace apbd_cw7_s32564.Entities;

public class Component
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int ComponentManufacturerId { get; set; }
    public ComponentManufacturer? ComponentManufacturers { get; set; }
    public int ComponentTypeId { get; set; }
    public ComponentType? ComponentsType { get; set; }
    public ICollection<PcComponent> PcComponents { get; set; } = new List<PcComponent>();
}