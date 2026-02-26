using LapShop.Entities;

namespace LapShop;

public interface ISalesInvoice
{
    public bool Save(TbSalesInvoice item,List<TbSalesInvoiceItem> salesinvoiceitems, bool IsNew);
}
