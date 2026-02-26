using LapShop.Entities;
using Microsoft.EntityFrameworkCore;

namespace LapShop;

public class ClsSalesInvoice : ISalesInvoice
{
    LapShopDbContext _Ctx;
    ISalesInvoiceItems _ClsSalesInvoiceItems;
    public ClsSalesInvoice(LapShopDbContext context,ISalesInvoiceItems salesInvoiceItems)
    {
        _Ctx = context;
        _ClsSalesInvoiceItems = salesInvoiceItems;
    }
    public bool Save(TbSalesInvoice item,List<TbSalesInvoiceItem> salesinvoiceitems, bool IsNew)
    {
        using var transaction = _Ctx.Database.BeginTransaction();
        try
        {
            item.CurrentState = 1;
            if (IsNew)
            {
                item.CreatedBy = "1";
                item.CreatedDate = DateTime.Now;
                _Ctx.TbSalesInvoices.Add(item);
            }
            else
            {
                item.CreatedBy = "1";
                item.CreatedDate = DateTime.Now;
                _Ctx.Entry(item).State = EntityState.Modified;
            }

            _Ctx.SaveChanges();
            _ClsSalesInvoiceItems.Save(salesinvoiceitems,item.InvoiceId,true);
            
            transaction.Commit();
            return true;
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            throw new Exception();
        }
    }
}
