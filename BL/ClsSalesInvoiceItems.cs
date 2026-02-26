using LapShop.Entities;
using Microsoft.EntityFrameworkCore;

namespace LapShop;

public class ClsSalesInvoiceItems : ISalesInvoiceItems
{
    LapShopDbContext lapShopDbContext;
    public ClsSalesInvoiceItems(LapShopDbContext context)
    {
        lapShopDbContext = context;
    }
    public List<TbSalesInvoiceItem> GetSalesInvoiceById(int InvoiceId)
    {
        try
        {
            var tbSalesInvoice = lapShopDbContext.TbSalesInvoiceItems.
            Where(i => i.InvoiceId == InvoiceId).ToList();
            if (tbSalesInvoice == null)
            {
                return new List<TbSalesInvoiceItem>();
            }
            return tbSalesInvoice;
        }
        catch (Exception ex)
        {
            throw new Exception();
        }
    }

    public bool Save(List<TbSalesInvoiceItem> items, int salesInvoiceId, bool IsNew)
    {
        try
        {
            List<TbSalesInvoiceItem> dbInvoiceItems =
            GetSalesInvoiceById(items[0].InvoiceId);
            foreach (var interfaceItems in items)
            {
                var dbObject = dbInvoiceItems.Where(a => a.InvoiceItemId == interfaceItems.InvoiceItemId);
                if (dbObject != null)
                {
                    lapShopDbContext.Entry(dbObject).State = EntityState.Modified;
                }
                else
                {
                    interfaceItems.InvoiceId = salesInvoiceId;
                    lapShopDbContext.TbSalesInvoiceItems.Add(interfaceItems);
                }
            }

            foreach (var item in dbInvoiceItems)
            {
                var interfaceObject = items.Where(a => a.InvoiceItemId == item.InvoiceItemId);
                if (interfaceObject == null)
                {
                    lapShopDbContext.TbSalesInvoiceItems.Remove(item);
                }
            }

            lapShopDbContext.SaveChanges();
            return true;
        }
        catch
        {
            return false;
        }
    }
}
