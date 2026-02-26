using LapShop.Entities;

namespace LapShop;

public interface ISalesInvoiceItems
{
    public bool Save (List<TbSalesInvoiceItem> items,int salesInvoiceId, bool IsNew);
    public List<TbSalesInvoiceItem> GetSalesInvoiceById(int InvoiceId);
}
