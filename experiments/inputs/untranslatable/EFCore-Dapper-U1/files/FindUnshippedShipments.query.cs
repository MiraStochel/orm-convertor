public List<ShopShipment> FindUnshippedShipments()
{
    return ctx.ShopShipments
        .Where(s => s.Status < ShipmentStatus.Shipped)
        .ToList();
}
