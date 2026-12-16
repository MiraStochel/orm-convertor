using System;

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; }
}

public class ShopOrder
{
    public virtual int OrderId { get; set; }
    public virtual int CustomerId { get; set; }
    public virtual DateTime PlacedAt { get; set; }
    public virtual bool IsCancelled { get; set; }
}

public abstract class Payment
{
    public virtual int PaymentId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual decimal Amount { get; set; }
}

public class CardPayment : Payment
{
    public virtual string CardLast4 { get; set; }
}

public class BankTransfer : Payment
{
    public virtual string Iban { get; set; }
}
