public List<ShopShipment> FindShipmentsOfOrder(int companyId, int orderId)
{
    return ctx.ShopShipments
        .Where(s => s.CompanyId == companyId && s.OrderId == orderId)
        .ToList();
}
