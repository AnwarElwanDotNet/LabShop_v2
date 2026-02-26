using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LapShop.Entities;

public partial class TbItem
{
    [ValidateNever]
    public int ItemId { get; set; }
    [Required(ErrorMessage = "Please Enter Item Name")]
    public string ItemName { get; set; } = null!;//success
    [Required(ErrorMessage = "Please Enter SalesPrice")]
    [DataType(DataType.Currency, ErrorMessage = "Please Enter Valid SalesPrice")]
    [Range(100, 100000, ErrorMessage = "Please Enter SalesPrice Between 100 to 100000")]
    public decimal SalesPrice { get; set; }//success
    [Required(ErrorMessage = "Please Enter PurchasePrice")]
    [DataType(DataType.Currency, ErrorMessage = "Please Enter Valid PurchasePrice")]
    [Range(100, 100000, ErrorMessage = "Please Enter PurchasePrice Between 100 to 100000")]
    public decimal PurchasePrice { get; set; }//success
    [Required(ErrorMessage = "Please Enter CategoryId")]
    public int CategoryId { get; set; }//success
    [Required(ErrorMessage = "Please Enter ImageName")]
    public string? ImageName { get; set; }//success
    [ValidateNever]
    public DateTime CreatedDate { get; set; }
    [ValidateNever]
    public string CreatedBy { get; set; } = null!;
    [ValidateNever]
    public int CurrentState { get; set; }
    [ValidateNever]
    public string? UpdatedBy { get; set; }
    [ValidateNever]
    public DateTime? UpdatedDate { get; set; }
    [ValidateNever]
    public string? Description { get; set; }
    [Required(ErrorMessage = "Please Enter Gpu")]

    public string? Gpu { get; set; }//success
    [Required(ErrorMessage = "Please Enter HardDisk")]
    public string? HardDisk { get; set; }//success
    [Required(ErrorMessage = "Please Enter ItemTypeId")]
    public int? ItemTypeId { get; set; }//success
    [Required(ErrorMessage = "Please Enter Processor")]
    public string? Processor { get; set; }//success
    [Required(ErrorMessage = "Please Enter RamSize")]
    public int? RamSize { get; set; }//success
    [Required(ErrorMessage = "Please Enter ScreenReslution")]
    public string? ScreenReslution { get; set; }//success
    [Required(ErrorMessage = "Please Enter ScreenSize")]
    public string? ScreenSize { get; set; }
    [Required(ErrorMessage = "Please Enter Weight")]
    public string? Weight { get; set; }
    [Required(ErrorMessage = "Please Enter OsId")]
    public int? OsId { get; set; }//success
    [ValidateNever]
    [JsonIgnore]
    public virtual TbCategory Category { get; set; } = null!;
    [ValidateNever]
    public virtual TbItemType? ItemType { get; set; }
    [ValidateNever]
    public virtual TbO? Os { get; set; }

    public virtual ICollection<TbItemDiscount> TbItemDiscounts { get; set; } = new List<TbItemDiscount>();

    public virtual ICollection<TbItemImage> TbItemImages { get; set; } = new List<TbItemImage>();

    public virtual ICollection<TbPurchaseInvoiceItem> TbPurchaseInvoiceItems { get; set; } = new List<TbPurchaseInvoiceItem>();

    public virtual ICollection<TbSalesInvoiceItem> TbSalesInvoiceItems { get; set; } = new List<TbSalesInvoiceItem>();

    public virtual ICollection<TbCustomer> Customers { get; set; } = new List<TbCustomer>();
}
